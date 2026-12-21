using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif
    //[ChildType(typeof(AttributeEntry))]
    [ComponentOf(typeof(Item))]
    public class EquipInfoComponent:Entity,IAwake,IDestroy

#if SERVER
        ,ISerializeToEntity,IDeserialize
#endif
    {
        public bool IsInited = false;

        //装备评分
        public int Score = 0;
        
#if SERVER
        [BsonIgnore]
#endif
        public List<EntityRef<AttributeEntry>> EntryList = new List<EntityRef<AttributeEntry>>();
    }
}
