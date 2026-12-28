using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    /// <summary>
    /// Map 纤程初始化。LSMap 由 StartSceneConfig 配置行创建（SceneType 填 LSMap）。
    /// </summary>
    [Invoke(SceneType.LSMap)]
    public class FiberInit_LSMap: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ProcessInnerSender>();
            root.AddNode<MessageSender>();
            root.AddNode<RoomManagerNode>();
            root.AddNode<LocationProxyNode>();
            root.AddNode<MessageLocationSenderNode>();

            await UniTask.CompletedTask;
        }
    }
}
