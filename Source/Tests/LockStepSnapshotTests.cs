using System.Collections.Generic;
using Lemon.Tests.Infrastructure;
using TrueSync;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 帧同步移植的关键回归：LSWorld 快照必须能被正确序列化/反序列化（含实体 Id），
    /// 并且序列化字节稳定（客户端与服务端靠逐字节 hash 判断是否同步）。
    ///
    /// 快照走 Bson（RoomSystem.SaveLSWorld）：MemoryPack 的实体序列化不写 Entity.Id，
    /// 而帧同步的输入是按 unit Id 索引的，必须保留 Id。
    /// </summary>
    public class LockStepSnapshotTests
    {
        private static Room CreateRoom(Scene scene, long playerId)
        {
            Room room = scene.AddNode<Room>();
            room.LSWorld = new LSWorld(SceneType.LSLockStepServer);

            LockStepUnitInfo unitInfo = LockStepUnitInfo.Create();
            unitInfo.PlayerId = playerId;
            unitInfo.Position = new TSVector(20, 0, -10);
            unitInfo.Rotation = TSQuaternion.identity;

            room.Init(new List<LockStepUnitInfo> { unitInfo }, TimeInfo.Instance.ServerNow());
            return room;
        }

        private static OneFrameInputs CreateInputs(long playerId, TSVector2 v)
        {
            OneFrameInputs inputs = OneFrameInputs.Create();
            inputs.Inputs[playerId] = new LSInput { V = v };
            return inputs;
        }

        [Fact]
        public void Snapshot_RoundTrip_KeepsIdsAndBytes()
        {
            LemonTestHost.EnsureInitialized();
            Scene scene = LemonTestHost.CreateScene();

            Room room = CreateRoom(scene, 10001);
            room.Update(CreateInputs(10001, new TSVector2(1, 0)));

            byte[] bytes = MongoHelper.Serialize(room.LSWorld);
            LSWorld copy = MongoHelper.Deserialize<LSWorld>(bytes);
            Assert.NotNull(copy);

            // 反序列化出来的单位必须还在（Id 也保留），位置也要一致
            LSUnitNode unitNode = copy.GetNode<LSUnitNode>();
            Assert.NotNull(unitNode);
            LSUnit unit = unitNode.GetChild<LSUnit>(10001);
            Assert.NotNull(unit);
            Assert.Equal(10001, unit.Id);
            Assert.NotNull(unit.GetNode<LSInputNode>());
            Assert.Equal(room.LSWorld.GetNode<LSUnitNode>().GetChild<LSUnit>(10001).Position, unit.Position);

            // 再序列化一次，字节必须完全一致（hash 比对依赖这个）
            byte[] copyBytes = MongoHelper.Serialize(copy);
            Assert.Equal(bytes, copyBytes);
            Assert.Equal(bytes.Hash(0, bytes.Length), copyBytes.Hash(0, copyBytes.Length));

            copy.Dispose();
        }

        [Fact]
        public void Snapshot_FrameBuffer_Hash_IsStableAcrossRestore()
        {
            LemonTestHost.EnsureInitialized();
            Scene scene = LemonTestHost.CreateScene();

            Room room = CreateRoom(scene, 20001);
            room.Update(CreateInputs(20001, new TSVector2(0, 1)));
            int snapshotFrame = room.LSWorld.Frame - 1;

            // 从「应用这一帧输入之前」的快照恢复，再跑同一帧，结果必须与在线世界逐字节一致
            LSWorld restored = room.GetLSWorld(SceneType.LSLockStepServer, snapshotFrame);
            Assert.NotNull(restored);
            // 反序列化出来的世界要挂回场景树，LSEntity 才会重新注册到 LSUpdater（Rollback 里也是这么做的）
            scene.AddChild(restored);
            LSUnitNode unitNode = restored.GetNode<LSUnitNode>();
            LSUnit unit = unitNode.GetChild<LSUnit>(20001);
            Assert.NotNull(unit);
            unit.GetNode<LSInputNode>().LSInput = new LSInput { V = new TSVector2(0, 1) };
            restored.Update();

            byte[] liveBytes = MongoHelper.Serialize(room.LSWorld);
            byte[] restoredBytes = MongoHelper.Serialize(restored);
            Assert.Equal(liveBytes, restoredBytes);
            Assert.Equal(liveBytes.Hash(0, liveBytes.Length), restoredBytes.Hash(0, restoredBytes.Length));

            restored.Dispose();
        }

        [Fact]
        public void DeterministicSimulation_SameInputs_SameHash()
        {
            LemonTestHost.EnsureInitialized();
            Scene sceneA = LemonTestHost.CreateScene();
            Scene sceneB = LemonTestHost.CreateScene();

            Room roomA = CreateRoom(sceneA, 30001);
            Room roomB = CreateRoom(sceneB, 30001);

            TSVector2[] inputs =
            {
                new(1, 0), new(0, 1), new(-1, 0), new(0, -1), new(1, 1),
            };

            foreach (TSVector2 v in inputs)
            {
                roomA.Update(CreateInputs(30001, v));
                roomB.Update(CreateInputs(30001, v));
            }

            byte[] bytesA = MongoHelper.Serialize(roomA.LSWorld);
            byte[] bytesB = MongoHelper.Serialize(roomB.LSWorld);
            Assert.Equal(bytesA.Hash(0, bytesA.Length), bytesB.Hash(0, bytesB.Length));
        }
    }
}
