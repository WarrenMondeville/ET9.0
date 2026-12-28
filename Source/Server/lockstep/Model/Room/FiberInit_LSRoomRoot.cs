using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    /// <summary>
    /// 房间纤程由 Map 纤程按需创建（见 Match2Map_GetRoomHandler），不是配置场景。
    /// </summary>
    [Invoke(SceneType.LSRoomRoot)]
    public class FiberInit_LSRoomRoot: AInvokeHandler<FiberInit, UniTask>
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

            await UniTask.CompletedTask;
        }
    }
}
