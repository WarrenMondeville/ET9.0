using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    [Invoke(SceneType.NetInner)]
    public class FiberInit_NetInner: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            StartProcessConfig startProcessConfig = StartProcessConfigCategory.Instance.Get(fiberInit.Fiber.Process);
            root.AddNode<ProcessOuterSender, IPEndPoint>(startProcessConfig.IPEndPoint);
            root.AddNode<ProcessInnerSender>();

            await UniTask.CompletedTask;
        }
    }
}