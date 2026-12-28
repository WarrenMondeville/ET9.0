using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    [Event(SceneType.StateSync)]
    public class AfterCreateClientScene_AddNode : AEvent<Scene, EventType.AfterCreateClientScene>
    {
        protected override async UniTask Run(Scene scene, EventType.AfterCreateClientScene args)
        {
            scene.AddNode<UIEventNode>();
            scene.AddNode<UINode>();
            scene.AddNode<ResourcesLoaderNode>();
            scene.AddNode<UIPathNode>();
            RedDotNode redDotNode = scene.AddNode<RedDotNode>();
            redDotNode.AddRedDotNode("Root", "Role", false);
            redDotNode.AddRedDotNode("Root", "Forge", false);
            redDotNode.AddRedDotNode("Root", "Task", false);
            redDotNode.AddRedDotNode("Root", "UpLevelButton", false);
            redDotNode.AddRedDotNode("Root", "AddAttribute", false);

            await scene.GetNode<UINode>().ShowWindowAsync(WindowID.WindowID_Login);
        }
    }

    [Event(SceneType.Current)]
    public class AfterCreateCurrentScene_AddNode : AEvent<Scene, AfterCreateCurrentScene>
    {
        protected override async UniTask Run(Scene scene, AfterCreateCurrentScene args)
        {
            scene.AddNode<ResourcesLoaderNode>();
            await UniTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class SceneChangeStart_AddNode : AEvent<Scene, EventType.SceneChangeStart>
    {
        protected override async UniTask Run(Scene root, EventType.SceneChangeStart args)
        {
            try
            {
                Scene currentScene = CurrentScenesNode.CurrentScene(root);
                ResourcesLoaderNode resourcesLoaderNode = currentScene.GetNode<ResourcesLoaderNode>();
                await GodotSceneService.ChangeSceneAsync(resourcesLoaderNode, currentScene.Name);
                currentScene.AddNode<OperaNode>();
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
        protected override async UniTask Run(Scene scene, EventType.SceneChangeFinish args)
        {
            UINode uiNode = args.ClientScene.GetNode<UINode>();
            uiNode.ClearAllWindow();
            await uiNode.ShowWindowAsync(WindowID.WindowID_Main);
        }
    }
}
