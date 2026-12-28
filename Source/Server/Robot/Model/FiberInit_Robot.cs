using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [Invoke(SceneType.Robot)]
    public class FiberInit_Robot: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<PlayerNode>();
            root.AddNode<CurrentScenesNode>();
            root.AddNode<ObjectWait>();
            
            root.SceneType = SceneType.StateSync;

            await EventSystem.Instance.PublishAsync(root, new AppStartInitFinish());
            await LoginHelper.LoginByRouterAsync(root, "127.0.0.1:10101", root.Name, "");
            await EnterMapHelper.EnterMapAsync(root);
            
            root.AddNode<AINode, int>(1);
        }
    }
}
