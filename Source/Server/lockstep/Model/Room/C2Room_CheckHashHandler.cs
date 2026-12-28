using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    /// <summary>
    /// 客户端上报某帧的世界 hash，服务端对不上就把服务端快照发回去让客户端对拍。
    /// </summary>
    [MessageHandler(SceneType.LSRoomRoot)]
    public class C2Room_CheckHashHandler: MessageHandler<Scene, C2Room_CheckHash>
    {
        protected override async UniTask Run(Scene root, C2Room_CheckHash message)
        {
            Room room = root.GetNode<Room>();
            if (room == null)
            {
                return;
            }

            long hash = room.FrameBuffer.GetHash(message.Frame);
            if (message.Hash != hash)
            {
                byte[] bytes = room.FrameBuffer.Snapshot(message.Frame);
                Room2C_CheckHashFail room2CCheckHashFail = Room2C_CheckHashFail.Create();
                room2CCheckHashFail.Frame = message.Frame;
                room2CCheckHashFail.LSWorldBytes = bytes;
                room.Root().GetNode<MessageLocationSenderNode>().Get(LocationType.GateSession).Send(message.PlayerId, room2CCheckHashFail);
            }

            await UniTask.CompletedTask;
        }
    }
}
