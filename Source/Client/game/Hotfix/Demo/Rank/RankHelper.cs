using System;

namespace ET.Client
{
    public static class RankHelper
    {
        public static async ETTask<int> GetRankInfo(Scene zoneScene)
        {
            Rank2C_GetRansInfo rank2CGetRansInfo = null;
            try
            {
                rank2CGetRansInfo = await zoneScene.GetComponent<ClientSenderComponent>().Call(C2Rank_GetRansInfo.Create().With(__m => {  })) as Rank2C_GetRansInfo;
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
               return ErrorCode.ERR_NetWorkError;
            }
            
            zoneScene.GetComponent<RankComponent>().ClearAll();
            for (int i = 0; i < rank2CGetRansInfo.RankInfoProtoList.Count; i++)
            {
                zoneScene.GetComponent<RankComponent>().Add(rank2CGetRansInfo.RankInfoProtoList[i]);
            }

            return rank2CGetRansInfo.Error;
        }
    }
}