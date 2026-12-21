using System;

namespace ET.Client
{
    [FriendOf(typeof(Production))]
    public static class ProductionSystem
    {
        public static void FromMessage(this Production self, ProductionProto productionProto)
        {
            //self.Id = productionProto.Id;
            self.ConfigId = productionProto.ConfigId;
            self.ProductioniState = productionProto.ProductionState;
            self.StartTime = productionProto.StartTime;
            self.TargetTime = productionProto.TargetTime;
        }

        public static bool IsMakingState(this Production self)
        {
            return self.ProductioniState == (int) ProductionState.Making;
        }
        
        public static bool IsMakingTimeOver(this Production self)
        {
            return self.TargetTime <= TimeInfo.Instance.ServerNow();
        }

        public static float GetRemainTimeValue(this Production self)
        {
            long RemainTime = TimeInfo.Instance.ServerNow()- self.StartTime;;
 

            long totalTime = self.TargetTime - self.StartTime;
            float per = (float)RemainTime/totalTime;
            if (per>=1)
            {
                per = 1f;
            }

            return per;
        }
        
        public static string GetRemainTimeStr(this Production self)
        {
            int RemainTime = (int)Math.Round((self.TargetTime - TimeInfo.Instance.ServerNow())*0.001f);

            return $"剩余时间为: {RemainTime}秒";
        }
        
    }
}