namespace ET.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinishEventAsyncCreateUIHelp : AEvent<Scene, ET.EventType.SceneChangeFinish>
    {

        protected override async ETTask Run(Scene scene, ET.EventType.SceneChangeFinish a)
        {
            //UIHelper.Create(args.CurrentScene, UIType.UIHelp, UILayer.Mid).NoContext();
            await ETTask.CompletedTask;
            
        }
    }
}
