using System;
using System.Collections.Generic;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif

namespace ET.Client
{
    //[ChildType(typeof (Item))]
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class BagComponent: Entity, IAwake, IDestroy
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

        public void Clear()
        {
    ForeachHelper.Foreach(this.ItemsDic, (id, item) => { item.Entity?.Dispose(); });
    this.ItemsDic.Clear();
    this.ItemsMap.Clear();
        }

        public Item GetItemById(long id)
        {
    if (this.ItemsDic.TryGetValue(id, out EntityRef<Item> itemRef))
    {
        return itemRef.Entity;
    }

    return null;
        }

        public int GetItemCountByType(ItemType type)
        {
    if (!this.ItemsMap.ContainsKey((int) type))
    {
        return 0;
    }

    return this.ItemsMap[(int) type].Count;
        }

        public List<Item> GetItemsByType(ItemType type)
        {
    List<Item> result = new List<Item>();
    foreach (EntityRef<Item> itemRef in this.ItemsMap[(int) type])
    {
        if (itemRef.Entity != null)
        {
            result.Add(itemRef.Entity);
        }
    }
    return result;
        }

        public void AddItem(Item item)
        {
    this.AddChild(item);
    this.ItemsDic.Add(item.Id, item);
    this.ItemsMap.Add(item.Config.Type, item);
        }

        public void RemoveItem(Item item)
        {
    if (item == null)
    {
        Log.Error("bag item is null");
        return;
    }

    this.ItemsDic.Remove(item.Id);
    this.ItemsMap.Remove(item.Config.Type, item);
    item?.Dispose();
        }

        public bool IsMaxLoad()
        {
    Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));

    var max = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.MaxBagCapcity);
    return this.ItemsDic.Count >= max;
        }
    }
}
