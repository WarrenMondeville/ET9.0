namespace ET.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinishEvent_ShowMain: AEvent<Scene, EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene s, EventType.SceneChangeFinish args)
        {
            Log.Debug("SceneChangeFinish");

            // 场景切换完成后清掉上一场景残留的窗口，再进入主界面。
            // 注意：WindowID_Main 对应的预制体必须存在（Assets/Res/UI/Dlg/DlgMain.prefab），
            // 否则 UIComponent 会打 "UI prefab load failed" 并跳过，界面停在黑屏。
            args.ClientScene.GetComponent<UIComponent>().ClearAllWindow();
            await args.ClientScene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Main);
        }
    }
}
