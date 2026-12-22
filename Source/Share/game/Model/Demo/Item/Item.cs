using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    [EnableMethod]
    [ChildOf]
    public partial class Item: Entity, IAwake<int>, IDestroy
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

        private void Awake(int a)
        {
            this.ConfigId = a;
        }

        private void Destroy()
        {
            this.Quality = 0;
            this.ConfigId = 0;
        }

        public void FromMessage(ItemInfo itemInfo)
        {
            //self.Id = itemInfo.ItemUid;
            this.Quality = itemInfo.ItemQulity;
            this.ConfigId = itemInfo.ItemConfigId;
            if (itemInfo.EquipInfo!=null)
            {
                EquipInfoComponent equipInfoComponent = this.GetComponent<EquipInfoComponent>();
                if (equipInfoComponent == null)
                {
                    equipInfoComponent = this.AddComponent<EquipInfoComponent>();
                }
                equipInfoComponent.FromMessage(itemInfo.EquipInfo);
            }

        }

        public class Item_int_AwakeSystem: AwakeSystem<Item, int>
        {
            protected override void Awake(Item self, int a)
            {
                self.Awake(a);
            }
        }

        public class Item_DestroySystem: DestroySystem<Item>
        {
            protected override void Destroy(Item self)
            {
                self.Destroy();
            }
        }

    }
}