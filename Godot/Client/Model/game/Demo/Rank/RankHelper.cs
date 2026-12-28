using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    public static class RankHelper
    {
        public static async UniTask<int> GetRankInfo(Scene zoneScene)
        {
            Rank2C_GetRansInfo rank2CGetRansInfo = null;
            try
            {
                rank2CGetRansInfo = await zoneScene.GetNode<ClientSenderNode>().Call(C2Rank_GetRansInfo.Create().With(__m => {  })) as Rank2C_GetRansInfo;
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
               return ErrorCode.ERR_NetWorkError;
            }
            
            zoneScene.GetNode<RankNode>().ClearAll();
            for (int i = 0; i < rank2CGetRansInfo.RankInfoProtoList.Count; i++)
            {
                zoneScene.GetNode<RankNode>().Add(rank2CGetRansInfo.RankInfoProtoList[i]);
            }

            return rank2CGetRansInfo.Error;
        }
    }
}