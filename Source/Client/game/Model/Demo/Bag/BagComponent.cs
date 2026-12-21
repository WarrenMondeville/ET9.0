using System.Collections.Generic;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif

namespace ET.Client
{
    //[ChildType(typeof (Item))]
    [ComponentOf(typeof(Scene))]
    public class BagComponent: Entity, IAwake, IDestroy
#if SERVER
            , IDeserialize, ITransfer, IUnitCache
#endif
    {
#if SERVER
        [BsonIgnore] //序列化和反序列化会被忽略掉,不会被存储到缓存服和数据库
#endif
        public Dictionary<long, EntityRef<Item>> ItemsDic = new Dictionary<long, EntityRef<Item>>();
#if SERVER
        [BsonIgnore]
#endif
        public MultiMap<int, EntityRef<Item>> ItemsMap = new MultiMap<int, EntityRef<Item>>();
#if SERVER
        [BsonIgnore]
        public M2C_ItemUpdateOpInfo message = M2C_ItemUpdateOpInfo.Create();
#endif
    }
}
