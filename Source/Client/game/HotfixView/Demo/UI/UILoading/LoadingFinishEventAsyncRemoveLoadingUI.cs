using ET.EventType;

namespace ET
{
    [Event(SceneType.StateSync)]
    public class LoadingFinishEventAsyncRemoveLoadingUI : AEvent<Scene,EventType.LoadingFinish>
    {
        /*
        protected override void Run(EventType.LoadingFinish args)
        {
            //UIHelper.Create(args.Scene, UIType.UILoading, UILayer.Mid).NoContext();
        }
        */

        protected override ETTask Run(Scene scene, LoadingFinish a)
        {
            throw new System.NotImplementedException();
        }
    }
}
