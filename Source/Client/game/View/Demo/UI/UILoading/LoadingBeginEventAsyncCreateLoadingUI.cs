using ET.EventType;
using UnityEngine;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class LoadingBeginEventAsyncCreateLoadingUI : AEvent<Scene, EventType.LoadingBegin>
    {
        /*protected override void Run(EventType.LoadingBegin args)
        {
            //UIHelper.Create(args.Scene, UIType.UILoading, UILayer.Mid).NoContext();
        }*/

        protected override ETTask Run(Scene scene, LoadingBegin a)
        {
            throw new System.NotImplementedException();
        }
    }
}
