using System;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class AfterCreateClientScene_AddComponent : AEvent<Scene, EventType.AfterCreateClientScene>
    {
        protected override async ETTask Run(Scene scene, EventType.AfterCreateClientScene args)
        {
            scene.AddComponent<UIEventComponent>();
            scene.AddComponent<UIComponent>();
            scene.AddComponent<ResourcesLoaderComponent>();
            scene.AddComponent<UIPathComponent>();
            RedDotComponent redDotComponent = scene.AddComponent<RedDotComponent>();
            redDotComponent.AddRedDotNode("Root", "Role", false);
            redDotComponent.AddRedDotNode("Root", "Forge", false);
            redDotComponent.AddRedDotNode("Root", "Task", false);
            redDotComponent.AddRedDotNode("Root", "UpLevelButton", false);
            redDotComponent.AddRedDotNode("Root", "AddAttribute", false);

            await scene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Login);
        }
    }

    [Event(SceneType.Current)]
    public class AfterCreateCurrentScene_AddComponent : AEvent<Scene, AfterCreateCurrentScene>
    {
        protected override async ETTask Run(Scene scene, AfterCreateCurrentScene args)
        {
            scene.AddComponent<ResourcesLoaderComponent>();
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class SceneChangeStart_AddComponent : AEvent<Scene, EventType.SceneChangeStart>
    {
        protected override async ETTask Run(Scene root, EventType.SceneChangeStart args)
        {
            try
            {
                Scene currentScene = CurrentScenesComponent.CurrentScene(root);
                ResourcesLoaderComponent resourcesLoaderComponent = currentScene.GetComponent<ResourcesLoaderComponent>();
                await GodotSceneService.ChangeSceneAsync(resourcesLoaderComponent, currentScene.Name);
                currentScene.AddComponent<OperaComponent>();
            }
            catch (Exception e)
            {
                Log.Error($"godot scene change start failed: {e}");
            }
        }
    }

    [Event(SceneType.Current)]
    public class SceneChangeFinishEvent_ShowMain : AEvent<Scene, EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene scene, EventType.SceneChangeFinish args)
        {
            UIComponent uiComponent = args.ClientScene.GetComponent<UIComponent>();
            uiComponent.ClearAllWindow();
            await uiComponent.ShowWindowAsync(WindowID.WindowID_Main);
        }
    }
}
