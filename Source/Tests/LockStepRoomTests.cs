using System;
using System.Collections.Generic;
using System.Linq;
using ET;
using ET.Tests.Infrastructure;
using TrueSync;
using Xunit;

namespace ET.Tests
{
    /// <summary>
    /// LSWorld / Room 的帧循环：确定性 id、输入落到单位、快照与录像记录、跨房间可重现。
    ///
    /// 这些用例直接对应移植时踩过的两个坑：
    /// 1. 组件 key / 实体 id 必须可跨进程复现（否则快照字节永远对不上）；
    /// 2. 快照必须写在实际推进帧之前（否则回滚会多算一帧）。
    /// </summary>
    public class LockStepRoomTests
    {
        private const long PlayerId = 10001;
        private static readonly TSVector StartPosition = new(20, 0, -10);

        public LockStepRoomTests()
        {
            EtTestHost.EnsureInitialized();
            EtTestHost.ClearLog();
        }

        private static Room CreateRoom(Scene scene, long playerId = PlayerId)
        {
            Room room = scene.AddComponent<Room>();
            room.LSWorld = new LSWorld(SceneType.LSLockStepServer);

            LockStepUnitInfo unitInfo = LockStepUnitInfo.Create();
            unitInfo.PlayerId = playerId;
            unitInfo.Position = StartPosition;
            unitInfo.Rotation = TSQuaternion.identity;

            room.Init(new List<LockStepUnitInfo> { unitInfo }, TimeInfo.Instance.ServerNow());
            return room;
        }

        private static LSUnit UnitOf(Room room, long playerId = PlayerId)
        {
            LSUnitComponent unitComponent = room.LSWorld.GetComponent<LSUnitComponent>();
            LSUnit unit = unitComponent.GetChild<LSUnit>(playerId);
            Assert.NotNull(unit);
            return unit;
        }

        // 真实流程里 Update 收到的 OneFrameInputs 就是 FrameBuffer 里的那一帧对象
        // （客户端 GetOneFrameMessages / 服务端 GetOneFrameMessage 都返回它），
        // 所以测试也写进 buffer，Record 才有内容可抄。
        private static OneFrameInputs InputOf(Room room, int frame, long playerId, float x, float y)
        {
            OneFrameInputs inputs = room.FrameBuffer.FrameInputs(frame);
            inputs.Inputs[playerId] = new LSInput { V = new TSVector2(x, y) };
            return inputs;
        }

        [Fact]
        public void LSEntityTypeHash_IsStableAndTypeBased()
        {
            // 必须是 Type.FullName 的 hash（跨进程稳定），不是 TypeHandle
            Assert.Equal(typeof (LSUnit).FullName.GetLongHashCode(), LSEntityTypeHash.Get(typeof (LSUnit)));
            Assert.Equal(typeof (LSWorld).FullName.GetLongHashCode(), LSEntityTypeHash.Get(typeof (LSWorld)));

            long unitHash = LSEntityTypeHash.Get(typeof (LSUnit));
            long componentHash = LSEntityTypeHash.Get(typeof (LSUnitComponent));
            long inputHash = LSEntityTypeHash.Get(typeof (LSInputComponent));
            Assert.NotEqual(unitHash, componentHash);
            Assert.NotEqual(componentHash, inputHash);
            Assert.NotEqual(unitHash, inputHash);

            // 缓存必须返回同一个值
            Assert.Equal(unitHash, LSEntityTypeHash.Get(typeof (LSUnit)));
        }

        [Fact]
        public void LSWorld_IdGenerator_IsDeterministic()
        {
            Scene sceneA = EtTestHost.CreateScene();
            Scene sceneB = EtTestHost.CreateScene();

            Room roomA = CreateRoom(sceneA);
            Room roomB = CreateRoom(sceneB);

            // 世界、单位组件、单位、输入组件的 id 都必须逐一相同
            Assert.Equal(roomA.LSWorld.Id, roomB.LSWorld.Id);

            LSUnitComponent unitComponentA = roomA.LSWorld.GetComponent<LSUnitComponent>();
            LSUnitComponent unitComponentB = roomB.LSWorld.GetComponent<LSUnitComponent>();
            Assert.Equal(unitComponentA.Id, unitComponentB.Id);

            LSUnit unitA = UnitOf(roomA);
            LSUnit unitB = UnitOf(roomB);
            Assert.Equal(unitA.Id, unitB.Id);
            Assert.Equal(PlayerId, unitA.Id); // 单位 id 就是 playerId（输入按它索引）

            LSInputComponent inputA = unitA.GetComponent<LSInputComponent>();
            LSInputComponent inputB = unitB.GetComponent<LSInputComponent>();
            Assert.NotNull(inputA);
            Assert.NotNull(inputB);
            Assert.Equal(inputA.Id, inputB.Id);

            // 组件 key 也必须是稳定 hash
            Assert.Equal(LSEntityTypeHash.Get(typeof (LSInputComponent)), unitA.GetComponentLongHashCode(typeof (LSInputComponent)));
        }

        [Fact]
        public void Room_Init_BuildsExpectedWorld()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);

            Assert.Equal(-1, room.AuthorityFrame);
            Assert.Equal(-1, room.PredictionFrame);
            Assert.Single(room.PlayerIds);
            Assert.Equal(PlayerId, room.PlayerIds[0]);
            Assert.NotNull(room.FrameBuffer);
            Assert.NotNull(room.FixedTimeCounter);
            Assert.Equal(LSConstValue.UpdateInterval, room.FixedTimeCounter.Interval);
            Assert.NotNull(room.Replay);
            Assert.Equal(0, room.LSWorld.Frame); // Init 把 frame 设成 frame + 1，默认 frame=-1

            LSUnit unit = UnitOf(room);
            Assert.Equal(StartPosition, unit.Position);
            Assert.Equal(TSQuaternion.identity, unit.Rotation);
            Assert.NotNull(unit.GetComponent<LSInputComponent>());

            Assert.Empty(EtTestHost.Log.GetErrors());
        }

        [Fact]
        public void Room_Update_AppliesInputByPlayerId()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);
            LSUnit unit = UnitOf(room);

            room.Update(InputOf(room, 0, PlayerId, 1, 0));

            Assert.True(unit.Position.x > StartPosition.x, $"x 没有增加: {unit.Position.x}");
            Assert.Equal(StartPosition.y, unit.Position.y);
            Assert.Equal(StartPosition.z, unit.Position.z);
            Assert.Equal(-1, room.AuthorityFrame); // 权威帧只由服务端/消息推进，Update 不动它
            Assert.Equal(1, room.LSWorld.Frame);
        }

        [Fact]
        public void Room_Update_MovesAxesSymmetrically()
        {
            Scene sceneA = EtTestHost.CreateScene();
            Scene sceneB = EtTestHost.CreateScene();
            Room roomA = CreateRoom(sceneA);
            Room roomB = CreateRoom(sceneB);

            roomA.Update(InputOf(roomA, 0, PlayerId, 1, 0));
            roomB.Update(InputOf(roomB, 0, PlayerId, 0, 1));

            FP dx = UnitOf(roomA).Position.x - StartPosition.x;
            FP dz = UnitOf(roomB).Position.z - StartPosition.z;

            // 同样的速度公式，x/z 两轴位移量必须相等（定点数精确相等）
            Assert.True(dx > default(FP));
            Assert.Equal(dx, dz);
        }

        [Fact]
        public void Room_Update_ZeroInput_DoesNotMove()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);
            LSUnit unit = UnitOf(room);

            room.Update(InputOf(room, 0, PlayerId, 0, 0));

            Assert.Equal(StartPosition, unit.Position);
            Assert.Equal(1, room.LSWorld.Frame); // 帧还是推进了，只是没位移
        }

        [Fact]
        public void Room_Update_IgnoresUnknownPlayer()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);
            LSUnit unit = UnitOf(room);

            // 未知玩家 id：不能 NRE，也不能影响已有单位
            room.Update(InputOf(room, 0, PlayerId + 99, 1, 1));

            Assert.Equal(StartPosition, unit.Position);
            Assert.Empty(EtTestHost.Log.GetErrors());
        }

        [Fact]
        public void Room_Update_SavesSnapshotAndHashBeforeAdvancing()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);
            room.AuthorityFrame = 0; // 服务端在推进权威帧之后才 Record

            room.Update(InputOf(room, 0, PlayerId, 1, 0));

            // 快照写在 frame 0（推进前），hash 与快照都非空
            Assert.NotEqual(0, room.FrameBuffer.GetHash(0));
            Assert.NotEmpty(room.FrameBuffer.Snapshot(0));

            // 录像：这一帧的输入 + 起始快照
            Assert.Single(room.Replay.FrameInputs);
            Assert.True(room.Replay.FrameInputs[0].Inputs.ContainsKey(PlayerId));
            Assert.Single(room.Replay.Snapshots);

            // 未推进权威帧时 Record 会跳过（避免记录还没确认的预测帧）
            Room room2 = CreateRoom(EtTestHost.CreateScene());
            room2.Update(InputOf(room2, 0, PlayerId, 1, 0));
            Assert.Empty(room2.Replay.FrameInputs);
            Assert.NotEmpty(room2.FrameBuffer.Snapshot(0));
        }

        [Fact]
        public void Room_GetLSWorld_RestoresPreFrameState()
        {
            Scene scene = EtTestHost.CreateScene();
            Room room = CreateRoom(scene);
            room.Update(InputOf(room, 0, PlayerId, 1, 0));

            int liveFrame = room.LSWorld.Frame;
            LSWorld restored = room.GetLSWorld(SceneType.LSLockStepClient, 0);
            Assert.NotNull(restored);

            // 快照是「应用这一帧输入之前」的状态
            Assert.Equal(0, restored.Frame);
            Assert.Equal(SceneType.LSLockStepClient, restored.SceneType); // 场景类型由调用方指定（客户端/服务端共用快照）

            LSUnitComponent unitComponent = restored.GetComponent<LSUnitComponent>();
            Assert.NotNull(unitComponent);
            LSUnit unit = unitComponent.GetChild<LSUnit>(PlayerId);
            Assert.NotNull(unit);
            Assert.Equal(StartPosition, unit.Position);

            // 反序列化后的世界还没挂回场景树，帧更新队列是空的；挂上去之后才会跑 ILSUpdate
            Assert.Equal(liveFrame, room.LSWorld.Frame);

            restored.Dispose();
        }

        [Fact]
        public void Room_Simulation_IsDeterministic()
        {
            Scene sceneA = EtTestHost.CreateScene();
            Scene sceneB = EtTestHost.CreateScene();
            Room roomA = CreateRoom(sceneA);
            Room roomB = CreateRoom(sceneB);

            (float X, float Y)[] inputs = { (1, 0), (0, 1), (-1, 0), (0, -1), (1, 1) };
            for (int frame = 0; frame < inputs.Length; ++frame)
            {
                roomA.Update(InputOf(roomA, frame, PlayerId, inputs[frame].X, inputs[frame].Y));
                roomB.Update(InputOf(roomB, frame, PlayerId, inputs[frame].X, inputs[frame].Y));
            }

            Assert.Equal(UnitOf(roomA).Position, UnitOf(roomB).Position);
            Assert.Equal(UnitOf(roomA).Rotation, UnitOf(roomB).Rotation);

            for (int frame = 0; frame < inputs.Length; ++frame)
            {
                Assert.Equal(roomA.FrameBuffer.GetHash(frame), roomB.FrameBuffer.GetHash(frame));
            }

            Assert.Empty(EtTestHost.Log.GetErrors());
        }
    }
}
