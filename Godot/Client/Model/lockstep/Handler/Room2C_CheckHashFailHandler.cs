using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    /// <summary>
    /// 服务端校验 hash 失败，把服务端世界发下来对拍。
    /// 这里不用 ToJson 打整个 LSWorld（会走 Bson 序列化整棵树），只打印帧号和单位数量。
    /// </summary>
    [MessageHandler(SceneType.StateSync)]
    public class Room2C_CheckHashFailHandler: MessageHandler<Scene, Room2C_CheckHashFail>
    {
        protected override async UniTask Run(Scene root, Room2C_CheckHashFail message)
        {
            LSWorld serverWorld = MongoHelper.Deserialize<LSWorld>(message.LSWorldBytes);
            using (Entity _ = root.AddChild(serverWorld))
            {
                LSUnitNode serverUnitNode = serverWorld.GetNode<LSUnitNode>();
                Log.Debug($"check hash fail, server: frame {message.Frame} unit count {serverUnitNode?.ChildrenCount() ?? 0}");
            }

            Room room = root.GetNode<Room>();
            LSWorld clientWorld = room.GetLSWorld(SceneType.LSLockStepClient, message.Frame);
            using (Entity _ = root.AddChild(clientWorld))
            {
                LSUnitNode clientUnitNode = clientWorld.GetNode<LSUnitNode>();
                Log.Debug($"check hash fail, client: frame {message.Frame} unit count {clientUnitNode?.ChildrenCount() ?? 0}");
            }

            await UniTask.CompletedTask;
        }
    }
}
