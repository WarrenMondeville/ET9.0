using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [Invoke(SceneType.UnitCache)]
    public class FiberInit_UnitCache: AInvokeHandler<FiberInit, UniTask>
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
            root.AddNode<UnitCacheNode>();
            await UniTask.CompletedTask;
        }
    }
}
