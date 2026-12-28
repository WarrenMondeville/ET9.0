using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    [Invoke(SceneType.Account)]
    public class FiberInit_Account: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<MessageSender>();
            root.AddNode<LocationProxyNode>();
            root.AddNode<MessageLocationSenderNode>();
            root.AddNode<DBManagerNode>();
            root.AddNode<TokenNode>();
            root.AddNode<AccountSessionsNode>();
            root.AddNode<ServerInfoManagerNode>();

            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.Get((int)root.Id);
            root.AddNode<NetNode, IKcpTransport>(new UdpTransport(startSceneConfig.InnerIPPort));
            await UniTask.CompletedTask;
        }
    }
}
