using System.Threading.Tasks;

namespace ET.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinishEvent_StartAdventure:AEvent<Scene, ET.EventType.SceneChangeFinish>
    {
        protected override async ETTask Run(Scene scene, ET.EventType.SceneChangeFinish a)
        {
            await RunAsync(a);
        }

        private static async ETTask RunAsync(ET.EventType.SceneChangeFinish a)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(a.CurrentScene);
            if (unit.GetComponent<NumericComponent>().GetAsInt(NumericType.AdventureState) == 0)//不在冒险闯关环节
            {
                return;
            }

            await a.ClientScene.Root().GetComponent<TimerComponent>().WaitAsync(3000);
            a.CurrentScene.GetComponent<AdventureComponent>().StartAdventure().NoContext();
        }


    }
}
