using System;
using System.Threading.Tasks;
using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class AdventureBattleReportEvent_RequestEndGameLevel: AEvent<Scene, EventType.AdventureBattleReport>
    {
        private static async ETTask RunAsync(AdventureBattleReport a)
        {
            if (Enum.Equals(a.BattleRoundResult, BattleRoundResult.KeepBattle))
            {
                return;
            }

            int errCode = await AdventureHelper.RequestEndGameLevel(a.ClientScene, (BattleRoundResult)a.BattleRoundResult, a.Round);

            if (errCode != ErrorCode.ERR_Success)
            {
                return;
            }

            await a.ClientScene.Root().GetComponent<TimerComponent>().WaitAsync(3000);
            CurrentScenesComponent.CurrentScene(a.ClientScene)?.GetComponent<AdventureComponent>()?.ResetAdventure();
        }

        protected override async ETTask Run(Scene scene, AdventureBattleReport a)
        {
            await RunAsync(a);
        }
    }
}