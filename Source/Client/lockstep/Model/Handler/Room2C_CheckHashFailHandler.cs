namespace ET.Client
{
    /// <summary>
    /// 服务端校验 hash 失败，把服务端世界发下来对拍。
    /// 这里不用 ToJson 打整个 LSWorld（会走 Bson 序列化整棵树），只打印帧号和单位数量。
    /// </summary>
    [MessageHandler(SceneType.StateSync)]
    public class Room2C_CheckHashFailHandler: MessageHandler<Scene, Room2C_CheckHashFail>
    {
        protected override async ETTask Run(Scene root, Room2C_CheckHashFail message)
        {
            LSWorld serverWorld = MongoHelper.Deserialize<LSWorld>(message.LSWorldBytes);
            using (Entity _ = root.AddChild(serverWorld))
            {
                LSUnitComponent serverUnitComponent = serverWorld.GetComponent<LSUnitComponent>();
                Log.Debug($"check hash fail, server: frame {message.Frame} unit count {serverUnitComponent?.ChildrenCount() ?? 0}");
            }

            Room room = root.GetComponent<Room>();
            LSWorld clientWorld = room.GetLSWorld(SceneType.LSLockStepClient, message.Frame);
            using (Entity _ = root.AddChild(clientWorld))
            {
                LSUnitComponent clientUnitComponent = clientWorld.GetComponent<LSUnitComponent>();
                Log.Debug($"check hash fail, client: frame {message.Frame} unit count {clientUnitComponent?.ChildrenCount() ?? 0}");
            }

            await ETTask.CompletedTask;
        }
    }
}
