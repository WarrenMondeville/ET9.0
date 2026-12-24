using System;
using System.Collections.Generic;

namespace ET
{
    public static class RoomSystem
    {
        public static Room Room(this Entity entity)
        {
            return entity.IScene as Room;
        }

        public static void Init(this Room self, List<LockStepUnitInfo> unitInfos, long startTime, int frame = -1)
        {
            self.StartTime = startTime;
            self.AuthorityFrame = frame;
            self.PredictionFrame = frame;
            self.Replay.UnitInfos = unitInfos;
            self.FrameBuffer = new FrameBuffer(frame);
            self.FixedTimeCounter = new FixedTimeCounter(self.StartTime, 0, LSConstValue.UpdateInterval);
            LSWorld lsWorld = self.LSWorld;
            lsWorld.Frame = frame + 1;
            lsWorld.AddComponent<LSUnitComponent>();
            for (int i = 0; i < unitInfos.Count; ++i)
            {
                LockStepUnitInfo unitInfo = unitInfos[i];
                LSUnitFactory.Init(lsWorld, unitInfo);
                self.PlayerIds.Add(unitInfo.PlayerId);
            }
        }

        public static void Update(this Room self, OneFrameInputs oneFrameInputs)
        {
            LSWorld lsWorld = self.LSWorld;
            // 设置输入到每个 LSUnit 身上
            LSUnitComponent unitComponent = lsWorld.GetComponent<LSUnitComponent>();
            foreach (var kv in oneFrameInputs.Inputs)
            {
                LSUnit lsUnit = unitComponent.GetChild<LSUnit>(kv.Key);
                if (lsUnit == null)
                {
                    continue;
                }

                LSInputComponent lsInputComponent = lsUnit.GetComponent<LSInputComponent>();
                if (lsInputComponent == null)
                {
                    continue;
                }

                lsInputComponent.LSInput = kv.Value;
            }

            if (!self.IsReplay)
            {
                // 保存当前帧场景数据
                self.SaveLSWorld();
                self.Record(self.LSWorld.Frame);
            }

            lsWorld.Update();
        }

        public static LSWorld GetLSWorld(this Room self, int sceneType, int frame)
        {
            byte[] bytes = self.FrameBuffer.Snapshot(frame);
            LSWorld lsWorld = MongoHelper.Deserialize<LSWorld>(bytes);
            lsWorld.SceneType = sceneType;
            return lsWorld;
        }

        private static void SaveLSWorld(this Room self)
        {
            int frame = self.LSWorld.Frame;
            // 用 Bson 而不是 MemoryPack：MemoryPack 的实体序列化不写 Entity.Id，帧同步的快照必须带上 Id
            byte[] bytes = MongoHelper.Serialize(self.LSWorld);
            self.FrameBuffer.SetSnapshot(frame, bytes);

            long hash = bytes.Hash(0, bytes.Length);

            self.FrameBuffer.SetHash(frame, hash);
        }

        // 记录需要存档的数据
        public static void Record(this Room self, int frame)
        {
            if (frame > self.AuthorityFrame)
            {
                return;
            }

            OneFrameInputs oneFrameInputs = self.FrameBuffer.FrameInputs(frame);
            OneFrameInputs saveInput = OneFrameInputs.Create();
            oneFrameInputs.CopyTo(saveInput);
            self.Replay.FrameInputs.Add(saveInput);
            if (frame % LSConstValue.SaveLSWorldFrameCount == 0)
            {
                byte[] bytes = self.FrameBuffer.Snapshot(frame);
                self.Replay.Snapshots.Add(bytes ?? Array.Empty<byte>());
            }
        }
    }
}
