namespace Lemon.Client
{
    public static class CurrentSceneFactory
    {
        public static Scene Create(long id, string name, CurrentScenesNode currentScenesNode)
        {
            Scene currentScene = EntitySceneFactory.CreateScene(currentScenesNode, id, IdGenerater.Instance.GenerateInstanceId(), SceneType.Current, name);
            currentScenesNode.Scene = currentScene;
            
            EventSystem.Instance.Publish(currentScene, new AfterCreateCurrentScene());
            return currentScene;
        }
    }
}