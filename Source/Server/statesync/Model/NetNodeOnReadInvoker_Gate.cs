using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [Invoke(SceneType.Gate)]
    public class NetNodeOnReadInvoker_Gate: AInvokeHandler<NetNodeOnRead>
    {
        public override void Handle(NetNodeOnRead args)
        {
            HandleAsync(args).Forget();
        }

        private async UniTask HandleAsync(NetNodeOnRead args)
        {
            Session session = args.Session;
            object message = args.Message;
            Scene root = args.Session.Root();
            // 根据消息接口判断是不是Actor消息，不同的接口做不同的处理,比如需要转发给Chat Scene，可以做一个IChatMessage接口
            switch (message)
            {
                case ISessionMessage:
                {
                    MessageSessionDispatcher.Instance.Handle(session, message);
                    break;
                }
                // 帧同步：客户端每帧输入直接转发给所在房间。
                case FrameMessage frameMessage:
                {
                    Player player = session.GetNode<SessionPlayerNode>().Player;
                    PlayerRoomNode playerRoomNode = player.GetNode<PlayerRoomNode>();
                    if (playerRoomNode == null)
                    {
                        Log.Error($"FrameMessage player not in room: {player.Id}");
                        break;
                    }

                    frameMessage.PlayerId = player.Id;
                    root.GetNode<MessageSender>().Send(playerRoomNode.RoomActorId, frameMessage);
                    break;
                }
                // 帧同步：房间消息（切场景完成、hash 校验）填上 PlayerId 后转发给所在房间。
                case IRoomMessage roomMessage:
                {
                    Player player = session.GetNode<SessionPlayerNode>().Player;
                    PlayerRoomNode playerRoomNode = player.GetNode<PlayerRoomNode>();
                    if (playerRoomNode == null)
                    {
                        Log.Error($"IRoomMessage player not in room: {player.Id}");
                        break;
                    }

                    roomMessage.PlayerId = player.Id;
                    root.GetNode<MessageSender>().Send(playerRoomNode.RoomActorId, roomMessage);
                    break;
                }
                case ILocationMessage actorLocationMessage:
                {
                    long unitId = session.GetNode<SessionPlayerNode>().Player.Id;
                    root.GetNode<MessageLocationSenderNode>().Get(LocationType.Unit).Send(unitId, actorLocationMessage);
                    break;
                }
                case ILocationRequest actorLocationRequest: // gate session收到actor rpc消息，先向actor 发送rpc请求，再将请求结果返回客户端
                {
                    long unitId = session.GetNode<SessionPlayerNode>().Player.Id;
                    int rpcId = actorLocationRequest.RpcId; // 这里要保存客户端的rpcId
                    long instanceId = session.InstanceId;
                    IResponse iResponse = await root.GetNode<MessageLocationSenderNode>().Get(LocationType.Unit).Call(unitId, actorLocationRequest);
                    iResponse.RpcId = rpcId;
                    // session可能已经断开了，所以这里需要判断
                    if (session.InstanceId == instanceId)
                    {
                        session.Send(iResponse);
                    }
                    break;
                }
                case IRequest actorRequest:  // 分发IActorRequest消息，目前没有用到，需要的自己添加
                {
                    break;
                }
                case IMessage actorMessage:  // 分发IActorMessage消息，目前没有用到，需要的自己添加
                {
                    break;
                }
				
                default:
                {
                    throw new Exception($"not found handler: {message}");
                }
            }
        }
    }
}