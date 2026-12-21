using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class UpdateChatInfoEvent_RefreshUI:AEvent<Scene,UpdateChatInfo>
    {
        protected override async ETTask Run(Scene scene, UpdateChatInfo a)
        {
            a.ClientScene.GetComponent<UIComponent>()?.GetDlgLogic<DlgChat>()?.Refresh();
            await ETTask.CompletedTask;
        }
    }
}