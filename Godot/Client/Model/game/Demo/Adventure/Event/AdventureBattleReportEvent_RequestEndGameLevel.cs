using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using Lemon.EventType;

namespace Lemon.Client
{
    [Event(SceneType.StateSync)]
    public class AdventureBattleReportEvent_RequestEndGameLevel: AEvent<Scene, EventType.AdventureBattleReport>
    {
        private static async UniTask RunAsync(AdventureBattleReport a)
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

            await a.ClientScene.Root().GetNode<TimerNode>().WaitAsync(3000);
            CurrentScenesNode.CurrentScene(a.ClientScene)?.GetNode<AdventureNode>()?.ResetAdventure();
        }

        protected override async UniTask Run(Scene scene, AdventureBattleReport a)
        {
            await RunAsync(a);
        }
    }
}