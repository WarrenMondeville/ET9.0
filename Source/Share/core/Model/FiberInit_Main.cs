using Cysharp.Threading.Tasks;
namespace Lemon
{
    [Invoke(SceneType.Main)]
    public class FiberInit_Main: AInvokeHandler<FiberInit, UniTask>
    {
        private static void EnsureSceneTypeSingletonInit()
        {
            try
            {
                SceneTypeSingleton.Instance.GetSceneType(Options.Instance.SceneName);
                return;
            }
            catch
            {
                // GetSceneType 抛出说明尚未初始化，需要调用 Awake
            }
            SceneTypeSingleton.Instance.Awake(typeof(SceneType));
        }

        public override async UniTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            
            // 确保 SceneTypeSingleton 已用 SceneType 初始化（解决 "not found scene type: 0 StateSync" 报错）
            EnsureSceneTypeSingletonInit();
            
            int sceneType = SceneTypeSingleton.Instance.GetSceneType(Options.Instance.SceneName);
            root.SceneType = sceneType;
            
            await EventSystem.Instance.PublishAsync(root, new EntryEvent1());
            await EventSystem.Instance.PublishAsync(root, new EntryEvent2());
            await EventSystem.Instance.PublishAsync(root, new EntryEvent3());
        }
    }
}