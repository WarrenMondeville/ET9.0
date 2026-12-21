using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class UpdateTaskInfoEvent_ShowRedDot: AEvent<Scene,EventType.UpdateTaskInfo>
    {
        protected override async ETTask Run(Scene s, UpdateTaskInfo a)
        {
            bool isExist = a.ClientScene.GetComponent<TaskComponent>().IsExistTaskComplete();

            if (isExist)
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Task");
            }
            else if (RedDotHelper.IsLogicAlreadyShow(a.ClientScene, "Task"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Task");
            }

            a.ClientScene.GetComponent<UIComponent>()?.GetDlgLogic<DlgTask>()?.Refresh();
            await ETTask.CompletedTask;
        
        }
    }
}