using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [Invoke(SceneType.NetClient)]
    public class FiberInit_NetClient: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<FiberParentNode>();
            await UniTask.CompletedTask;
        }
    }
}