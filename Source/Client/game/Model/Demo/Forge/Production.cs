using System;
namespace ET.Client
{
    public enum ProductionConsumType
    {
        Iron = 1,//铁
        Fur = 2,//皮毛
    }

    public enum ProductionState
    {
        Recived = 0, //已领取
        Making = 1, //正在制造 
    }
    [EnableMethod]
    [ChildOf(typeof(ForgeComponent))]
    public partial class Production: Entity, IAwake, IDestroy
#if SERVER
    ,ISerializeToEntity
#endif
    {
        public long StartTime = 0;
        public long TargetTime = 0;
        public int ConfigId = 0;
        public int ProductioniState = 0;

        public void FromMessage(ProductionProto productionProto)
        {
            //self.Id = productionProto.Id;
            this.ConfigId = productionProto.ConfigId;
            this.ProductioniState = productionProto.ProductionState;
            this.StartTime = productionProto.StartTime;
            this.TargetTime = productionProto.TargetTime;
        }

        public bool IsMakingState()
        {
            return this.ProductioniState == (int) ProductionState.Making;
        }

        public bool IsMakingTimeOver()
        {
            return this.TargetTime <= TimeInfo.Instance.ServerNow();
        }

        public float GetRemainTimeValue()
        {
            long RemainTime = TimeInfo.Instance.ServerNow()- this.StartTime;;


            long totalTime = this.TargetTime - this.StartTime;
            float per = (float)RemainTime/totalTime;
            if (per>=1)
            {
                per = 1f;
            }

            return per;
        }

        public string GetRemainTimeStr()
        {
            int RemainTime = (int)Math.Round((this.TargetTime - TimeInfo.Instance.ServerNow())*0.001f);

            return $"剩余时间为: {RemainTime}秒";
        }
    }
}