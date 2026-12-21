using System;
using System.Collections.Generic;

namespace ET.Client
{
    [FriendOf(typeof (BagComponent))]
    public static class BagComponentSystem
    {
        public static void Clear(this BagComponent self)
        {
            ForeachHelper.Foreach(self.ItemsDic, (id, item) => { item.Entity?.Dispose(); });
            self.ItemsDic.Clear();
            self.ItemsMap.Clear();
        }

        public static Item GetItemById(this BagComponent self, long id)
        {
            if (self.ItemsDic.TryGetValue(id, out EntityRef<Item> itemRef))
            {
                return itemRef.Entity;
            }

            return null;
        }

        public static int GetItemCountByType(this BagComponent self, ItemType type)
        {
            if (!self.ItemsMap.ContainsKey((int) type))
            {
                return 0;
            }

            return self.ItemsMap[(int) type].Count;
        }

        public static List<Item> GetItemsByType(this BagComponent self, ItemType type)
        {
            List<Item> result = new List<Item>();
            foreach (EntityRef<Item> itemRef in self.ItemsMap[(int) type])
            {
                if (itemRef.Entity != null)
                {
                    result.Add(itemRef.Entity);
                }
            }
            return result;
        }

        public static void AddItem(this BagComponent self, Item item)
        {
            self.AddChild(item);
            self.ItemsDic.Add(item.Id, item);
            self.ItemsMap.Add(item.Config.Type, item);
        }

        public static void RemoveItem(this BagComponent self, Item item)
        {
            if (item == null)
            {
                Log.Error("bag item is null");
                return;
            }

            self.ItemsDic.Remove(item.Id);
            self.ItemsMap.Remove(item.Config.Type, item);
            item?.Dispose();
        }

        public static bool IsMaxLoad(this BagComponent self)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());

            var max = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.MaxBagCapcity);
            return self.ItemsDic.Count >= max;
        }
    }
}
