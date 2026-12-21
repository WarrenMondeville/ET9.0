using System.Collections.Generic;

using MongoDB.Bson.Serialization.Attributes;


namespace ET.Server
{
    //[ChildType(typeof (Item))]
    public class BagComponent: Entity, IAwake, IDestroy, IDeserialize, ITransfer, IUnitCache
    {

        [BsonIgnore] //序列化和反序列化会被忽略掉,不会被存储到缓存服和数据库
        public Dictionary<long, Item> ItemsDic { get; set; } = new Dictionary<long, Item>();

        [BsonIgnore]
        public MultiMap<int, Item> ItemsMap { get; set; } = new MultiMap<int, Item>();
        [BsonIgnore]
        public M2C_ItemUpdateOpInfo message = M2C_ItemUpdateOpInfo.Create();
    }
}