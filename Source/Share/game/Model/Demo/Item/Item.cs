using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    [ChildOf]
    public class Item: Entity, IAwake<int>, IDestroy
#if SERVER
            , ISerializeToEntity
#endif
    {
        //物品配置ID
        public int ConfigId = 0;

        //物品品质
        public int Quality = 0;

#if SERVER
        [BsonIgnore]
#endif
        //物品配置数据
        public ItemConfig Config => ItemConfigCategory.Instance.Get(this.ConfigId);
    }
}