using System.Collections.Generic;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif


namespace ET.Client
{
    //[ChildType(typeof (Production))]
    [ComponentOf(typeof(Scene))]
    public class ForgeComponent: Entity, IAwake, IDestroy
#if SERVER
            , IDeserialize, ITransfer, IUnitCache
#endif
    {
#if SERVER
        [BsonIgnore]
#endif
        public Dictionary<long, long> ProductionTimedic = new Dictionary<long, long>();

        //生产队列
#if SERVER
        [BsonIgnore]
#endif
        public List<EntityRef<Production>> Productions = new List<EntityRef<Production>>();
    }
}
