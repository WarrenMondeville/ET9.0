using Cysharp.Threading.Tasks;
using System.Threading.Tasks;

namespace Lemon.Client
{
    [Event(SceneType.Current)]
    public class SceneChangeFinishEvent_StartAdventure:AEvent<Scene, Lemon.EventType.SceneChangeFinish>
    {
        protected override async UniTask Run(Scene scene, Lemon.EventType.SceneChangeFinish a)
        {
            await RunAsync(a);
        }

        private static async UniTask RunAsync(Lemon.EventType.SceneChangeFinish a)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(a.CurrentScene);
            if (unit.GetNode<NumericNode>().GetAsInt(NumericType.AdventureState) == 0)//不在冒险闯关环节
            {
                return;
            }

            await a.ClientScene.Root().GetNode<TimerNode>().WaitAsync(3000);
            a.CurrentScene.GetNode<AdventureNode>().StartAdventure().Forget();
        }


    }
}
