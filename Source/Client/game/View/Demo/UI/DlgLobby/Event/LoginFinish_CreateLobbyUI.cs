namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class LoginFinish_CreateLobbyUI: AEvent<Scene,EventType.LoginFinish>
    {
        protected override async ETTask Run(Scene s, EventType.LoginFinish args)
        {
            args.ClientScene.GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Login);
            await args.ClientScene.GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Lobby);
        }
    }
}