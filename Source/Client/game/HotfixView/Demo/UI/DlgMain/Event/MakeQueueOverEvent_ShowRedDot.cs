using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class MakeQueueOverEvent_ShowRedDot:AEvent<Scene,EventType.MakeQueueOver>
    {
        protected override async ETTask Run(Scene s, MakeQueueOver a)
        {
            bool isExist = a.ClientScene.GetComponent<ForgeComponent>().IsExistMakeQueueOver();

            if (isExist)
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Forge");
            }
            else if(RedDotHelper.IsLogicAlreadyShow(a.ClientScene,"Forge"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Forge");
            }

            await ETTask.CompletedTask;
        }
    }
}