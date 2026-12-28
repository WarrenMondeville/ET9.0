using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    [Invoke(SceneType.RouterManager)]
    public class FiberInit_RouterManager: AInvokeHandler<FiberInit, UniTask>
    {
        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddNode<TimerNode>();
            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.Get((int)root.Id);
            root.AddNode<HttpNode, string>($"http://*:{startSceneConfig.Port}/");

            await UniTask.CompletedTask;
        }
    }
}