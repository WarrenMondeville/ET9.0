using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [Invoke(SceneType.LoginCenter)]
    public class FiberInit_LoginCenter: AInvokeHandler<FiberInit, UniTask>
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
            root.AddNode<LoginInfoRecordNode>();
            await UniTask.CompletedTask;
        }
    }
}
