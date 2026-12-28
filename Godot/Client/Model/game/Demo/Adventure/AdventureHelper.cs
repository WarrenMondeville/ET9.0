using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;

namespace Lemon.Client
{
    public static class AdventureHelper
    {
        public static async UniTask<int> RequestStartGameLevel(Scene zoneScene, int levelId)
        {
            M2C_StartGameLevel response = null;
            try
            {
                response = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_StartGameLevel.Create().With(__m => { __m.LevelId = levelId; })) as M2C_StartGameLevel;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (response.Error!= ErrorCode.ERR_Success)
            {
                Log.Error(response.Error.ToString());
                return response.Error;
            }

            return ErrorCode.ERR_Success;
        }

        public static async Task<int> RequestEndGameLevel(Scene zoneScene, BattleRoundResult aBattleRoundResult, int aRound)
        {
            M2C_EndGameLevel endGameLevel = null;
            try
            {
                endGameLevel = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_EndGameLevel.Create().With(__m => { __m.BattleResult = (int) aBattleRoundResult; __m.Round = aRound; })) as M2C_EndGameLevel;
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
               return ErrorCode.ERR_NetWorkError;
            }

            if (endGameLevel.Error!= ErrorCode.ERR_Success)
            {
                Log.Error(endGameLevel.Error.ToString());
                return endGameLevel.Error;
            }

            return ErrorCode.ERR_Success;
        }
    }
}