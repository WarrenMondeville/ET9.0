namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class AfterCreateClientScene_AddComponent: AEvent<Scene, EventType.AfterCreateClientScene>
    {
        protected override async ETTask Run(Scene scene, EventType.AfterCreateClientScene args)
        {
            scene.AddComponent<UIEventComponent>();
            scene.AddComponent<UIComponent>();
            scene.AddComponent<ResourcesLoaderComponent>();
            
            scene.AddComponent<UIPathComponent>();
            scene.AddComponent<RedDotComponent>();
            RedDotComponent redDotComponent = scene.GetComponent<RedDotComponent>();
            redDotComponent.AddRedDotNode("Root", "Role", false);
            redDotComponent.AddRedDotNode("Root", "Forge", false);
            redDotComponent.AddRedDotNode("Root", "Task", false);
            redDotComponent.AddRedDotNode("Root", "UpLevelButton", false);
            redDotComponent.AddRedDotNode("Root", "AddAttribute", false);
            
            await GameObjectPoolHelper.InitPoolAsync("RedDot", 5);
            await scene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Login);
        }
    }
}
