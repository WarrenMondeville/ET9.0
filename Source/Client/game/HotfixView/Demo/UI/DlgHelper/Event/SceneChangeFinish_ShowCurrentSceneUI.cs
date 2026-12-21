namespace ET.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinish_ShowCurrentSceneUI: AEvent<Scene,EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene s, EventType.SceneChangeFinish args)
        {
            args.ClientScene.GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Lobby);
            await ETTask.CompletedTask;
        }
    }
    
}