using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [Invoke(SceneType.LSMatch)]
    public class FiberInit_LSMatch: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<MessageSender>();
            root.AddNode<MatchNode>();
            root.AddNode<LocationProxyNode>();
            root.AddNode<MessageLocationSenderNode>();

            await UniTask.CompletedTask;
        }
    }
}
