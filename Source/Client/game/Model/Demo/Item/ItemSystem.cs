namespace ET.Client
{
    [FriendOf(typeof(Item))]
    public class ItemAwakeSystem: AwakeSystem<Item, int>
    {
        protected override void Awake(Item self, int a)
        {
            self.ConfigId = a;
        }
    }

    [FriendOf(typeof(Item))]
    public class ItemDestroySystem: DestroySystem<Item>
    {
        protected override void Destroy(Item self)
        {
            self.Quality = 0;
            self.ConfigId = 0;
        }
    }
    
    [FriendOf(typeof(Item))]
    public static class ItemSystem
    {
        public static void FromMessage(this Item self, ItemInfo itemInfo)
        {
            //self.Id = itemInfo.ItemUid;
            self.Quality = itemInfo.ItemQulity;
            self.ConfigId = itemInfo.ItemConfigId;
            if (itemInfo.EquipInfo!=null)
            {
                EquipInfoComponent equipInfoComponent = self.GetComponent<EquipInfoComponent>();
                if (equipInfoComponent == null)
                {
                    equipInfoComponent = self.AddComponent<EquipInfoComponent>();
                }
                equipInfoComponent.FromMessage(itemInfo.EquipInfo);
            }


        }
    }
}