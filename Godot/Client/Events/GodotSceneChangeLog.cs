using System;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class GodotSceneChangeLog_Start: AEvent<Scene, EventType.SceneChangeStart>
    {
        protected override async ETTask Run(Scene root, EventType.SceneChangeStart args)
        {
            Log.Info($"[Godot] SceneChangeStart clientScene={args.ClientScene?.Id}");
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.Current)]
    public class GodotSceneChangeLog_Finish: AEvent<Scene, EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene root, EventType.SceneChangeFinish args)
        {
            Log.Info($"[Godot] SceneChangeFinish current={args.CurrentScene?.Name}");
            await ETTask.CompletedTask;
        }
    }
}
