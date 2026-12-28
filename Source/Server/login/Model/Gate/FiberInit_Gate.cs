using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    [Invoke(SceneType.Gate)]
    public class FiberInit_Gate: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<MessageSender>();
            root.AddNode<PlayerNode>();
            root.AddNode<GateSessionKeyNode>();
            root.AddNode<LocationProxyNode>();
            root.AddNode<MessageLocationSenderNode>();
            root.AddNode<DBManagerNode>();

            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.Get((int)root.Id);
            root.AddNode<NetNode, IKcpTransport>(new UdpTransport(startSceneConfig.InnerIPPort));
            await UniTask.CompletedTask;
        }
    }
}
