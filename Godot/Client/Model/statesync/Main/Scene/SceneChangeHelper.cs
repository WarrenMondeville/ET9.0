using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    public static partial class SceneChangeHelper
    {
        // 场景切换协程
        public static async UniTask SceneChangeTo(Scene root, string sceneName, long sceneInstanceId)
        {
            root.RemoveNode<AINode>();
            CurrentScenesNode currentScenesNode = root.GetNode<CurrentScenesNode>();
            currentScenesNode.Scene?.Dispose(); // 删除之前的CurrentScene，创建新的
            Scene currentScene = CurrentSceneFactory.Create(sceneInstanceId, sceneName, currentScenesNode);
            UnitNode unitNode = currentScene.AddNode<UnitNode>();

            // 可以订阅这个事件中创建Loading界面
            EventSystem.Instance.Publish(root, new EventType.SceneChangeStart() { ClientScene = root });
            // 等待CreateMyUnit的消息
            Wait_CreateMyUnit waitCreateMyUnit = await root.GetNode<ObjectWait>().Wait<Wait_CreateMyUnit>();
            M2C_CreateMyUnit m2CCreateMyUnit = waitCreateMyUnit.Message;
            Unit unit = UnitFactory.Create(currentScene, m2CCreateMyUnit.Unit);
            unitNode.Add(unit);
            root.GetNode<PlayerNode>().MyId = unit.Id;
            root.RemoveNode<AINode>();

            EventSystem.Instance.Publish(currentScene, new EventType.SceneChangeFinish() { ClientScene = root, CurrentScene = currentScene });
            // 通知等待场景切换的协程
            root.GetNode<ObjectWait>().Notify(new Wait_SceneChangeFinish());
        }
    }
}
