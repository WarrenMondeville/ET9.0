using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [Invoke(SceneType.Chat)]
    public class FiberInit_Chat: AInvokeHandler<FiberInit, UniTask>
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
            root.AddNode<ChatInfoUnitsNode>();
            await UniTask.CompletedTask;
        }
    }
}
