namespace ET.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinishEvent_CreateUIHelp : AEvent<Scene, EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene s, EventType.SceneChangeFinish args)
        {
            Log.Debug("SceneChangeFinish");
            //args.ClientScene.GetComponent<UIComponent>().CloseWindow(WindowID.WindowID_Loading);
            args.ClientScene.GetComponent<UIComponent>().ClearAllWindow();

            await args.ClientScene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Main);
            //await args.CurrentScene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Helper);
        }
    }
}
