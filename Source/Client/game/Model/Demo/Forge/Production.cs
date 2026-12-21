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
    [ChildOf(typeof(ForgeComponent))]
    public class Production: Entity, IAwake, IDestroy
#if SERVER
    ,ISerializeToEntity
#endif
    {
        public long StartTime = 0;
        public long TargetTime = 0;
        public int ConfigId = 0;
        public int ProductioniState = 0;
    }
}