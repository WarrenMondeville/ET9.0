using System.Collections.Generic;

using MongoDB.Bson.Serialization.Attributes;


namespace ET.Client
{
    //[ChildType(typeof (Item))]
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class EquipmentsComponent: Entity, IAwake, IDestroy
    {
        public Dictionary<int, EntityRef<Item>> EquipItems = new Dictionary<int, EntityRef<Item>>();

        private void Destroy()
        {
            this.Clear();
        }

        public void Clear()
        {
            foreach (EntityRef<Item> itemRef in this.EquipItems.Values)
            {
                itemRef.Entity?.Dispose();
            }

            this.EquipItems.Clear();
        }

        public Item GetItemById(long id)
        {
            if (this.Children.TryGetValue(id, out Entity entity))
            {
                return entity as Item;
            }

            return null;
        }

        public Item GetEquipItemByPosition(EquipPosition pos)
        {
            if (!this.EquipItems.TryGetValue((int) pos, out EntityRef<Item> itemRef))
            {
                return null;
            }

            return itemRef.Entity;
        }

        public void AddEquipItem(Item item)
        {
            if (this.EquipItems.TryGetValue(item.Config.EquipPosition, out EntityRef<Item> equipItemRef))
            {
                Log.Error($"Already equipItem in position{(EquipPosition) item.Config.EquipPosition}");
                return;
            }

            this.AddChild(item);
            this.EquipItems.Add(item.Config.EquipPosition, item);
        }

        public bool IsEquipItemByPosition(EquipPosition pos)
        {
            return this.EquipItems.ContainsKey((int) pos);
        }

        public bool UnEquipItem(Item item)
        {
            this.EquipItems.Remove(item.Config.EquipPosition);
            item?.Dispose();
            return true;
        }

        public class EquipmentsComponent_DestroySystem: DestroySystem<EquipmentsComponent>
        {
            protected override void Destroy(EquipmentsComponent self)
            {
                self.Destroy();
            }
        }

    }
}
