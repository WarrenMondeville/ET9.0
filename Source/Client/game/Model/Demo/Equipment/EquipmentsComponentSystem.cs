namespace ET.Client
{
    [FriendOf(typeof(EquipmentsComponent))]
    public class EquipmentsComponentDestroy: DestroySystem<EquipmentsComponent>
    {
        protected override void Destroy(EquipmentsComponent self)
        {
            self.Clear();
        }
    }

    [FriendOf(typeof (EquipmentsComponent))]
    public static class EquipmentsComponentSystem
    {
        public static void Clear(this EquipmentsComponent self)
        {
            foreach (EntityRef<Item> itemRef in self.EquipItems.Values)
            {
                itemRef.Entity?.Dispose();
            }

            self.EquipItems.Clear();
        }

        public static Item GetItemById(this EquipmentsComponent self, long id)
        {
            if (self.Children.TryGetValue(id, out Entity entity))
            {
                return entity as Item;
            }

            return null;
        }

        public static Item GetEquipItemByPosition(this EquipmentsComponent self, EquipPosition pos)
        {
            if (!self.EquipItems.TryGetValue((int) pos, out EntityRef<Item> itemRef))
            {
                return null;
            }

            return itemRef.Entity;
        }

        public static void AddEquipItem(this EquipmentsComponent self, Item item)
        {
            if (self.EquipItems.TryGetValue(item.Config.EquipPosition, out EntityRef<Item> equipItemRef))
            {
                Log.Error($"Already equipItem in position{(EquipPosition) item.Config.EquipPosition}");
                return;
            }

            self.AddChild(item);
            self.EquipItems.Add(item.Config.EquipPosition, item);
        }

        public static bool IsEquipItemByPosition(this EquipmentsComponent self, EquipPosition pos)
        {
            return self.EquipItems.ContainsKey((int) pos);
        }
        
        public static bool UnEquipItem(this EquipmentsComponent self, Item item)
        {
            self.EquipItems.Remove(item.Config.EquipPosition);
            item?.Dispose();
            return true;
        }
    }
}
