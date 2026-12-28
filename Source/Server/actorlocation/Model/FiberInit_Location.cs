using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    [Invoke(SceneType.Location)]
    public class FiberInit_Location: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<MessageSender>();
            root.AddNode<LocationManagerComoponent>();

            await UniTask.CompletedTask;
        }
    }
}