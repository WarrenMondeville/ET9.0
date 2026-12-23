using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 背包 / 装备容器。
    ///
    /// 这两块是客户端最容易被回包反复写的状态（整包清空 + 增量更新），
    /// 出错表现是"界面数量不动/装备串位/穿上后背包还留着"，都不会抛异常。
    /// </summary>
    public class ClientBagEquipmentTests: ClientTestBase
    {
        private static ItemInfo NewItemInfo(long uid, int configId, int quality = 0)
        {
            return new ItemInfo { ItemUid = uid, ItemConfigId = configId, ItemQulity = quality };
        }

        [Test]
        public void AddItem_ToBag_RegistersInIdAndTypeContainers()
        {
            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001, 2), ItemContainerType.Bag);

            Item item = bagComponent.GetItemById(1);
            Assert.IsNotNull(item, "加入背包后必须能按 uid 查到");
            Assert.AreEqual(1001, item.ConfigId);
            Assert.AreEqual(2, item.Quality, "品质要来自 ItemInfo，不是配置");
            Assert.AreEqual(1, bagComponent.GetItemCountByType(ItemType.Weapon));
            Assert.AreSame(bagComponent, item.Parent, "Item 必须挂成 BagComponent 的子节点");
        }

        [Test]
        public void AddItem_GroupsByConfigType()
        {
            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag); // Type=0 武器
            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1005), ItemContainerType.Bag); // Type=1 防具
            ItemHelper.AddItem(this.Root, NewItemInfo(3, 1009), ItemContainerType.Bag); // Type=2 戒指
            ItemHelper.AddItem(this.Root, NewItemInfo(4, 1013), ItemContainerType.Bag); // Type=3 道具

            Assert.AreEqual(1, bagComponent.GetItemCountByType(ItemType.Weapon));
            Assert.AreEqual(1, bagComponent.GetItemCountByType(ItemType.Armor));
            Assert.AreEqual(1, bagComponent.GetItemCountByType(ItemType.Ring));
            Assert.AreEqual(1, bagComponent.GetItemCountByType(ItemType.Prop));

            Assert.AreEqual(1, bagComponent.GetItemsByType(ItemType.Prop).Count);
            Assert.AreEqual(4, bagComponent.ChildrenCount());
        }

        [Test]
        public void RemoveItem_ClearsBothContainers_AndDisposes()
        {
            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            Item item = bagComponent.GetItemById(1);

            bagComponent.RemoveItem(item);

            Assert.IsNull(bagComponent.GetItemById(1), "ItemsDic 里必须删掉");
            Assert.AreEqual(0, bagComponent.GetItemCountByType(ItemType.Weapon), "ItemsMap 里也必须删掉");
            Assert.IsTrue(item.IsDisposed, "被移除的 Item 必须销毁，否则会漏在 Children 里");
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1002), ItemContainerType.Bag);
            Assert.AreEqual(2, bagComponent.ChildrenCount());

            bagComponent.Clear();

            Assert.AreEqual(0, bagComponent.ChildrenCount());
            Assert.IsNull(bagComponent.GetItemById(1));
            Assert.AreEqual(0, bagComponent.GetItemCountByType(ItemType.Weapon));
        }

        [Test]
        public void ItemHelper_RemoveItemById_UsesContainerType()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);

            ItemHelper.RemoveItemById(this.Root, 1, ItemContainerType.Bag);

            Assert.IsNull(this.Root.GetComponent<BagComponent>().GetItemById(1));
            Assert.IsNull(ItemHelper.GetItem(this.Root, 1, ItemContainerType.Bag));
        }

        [Test]
        public void IsMaxLoad_UsesMyUnitNumericCapcity()
        {
            // 阈值来自"我的单位"的 NumericType.MaxBagCapcity（默认配表 200），不是写死的常量
            Unit unit = ClientTestHost.CreateMyUnit(this.Root);
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            numericComponent.SetNoEvent(NumericType.MaxBagCapcity, 2);

            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();
            Assert.IsFalse(bagComponent.IsMaxLoad(), "0 件 / 上限 2：不该满");

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            Assert.IsFalse(bagComponent.IsMaxLoad(), "1 件 / 上限 2：不该满");

            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1002), ItemContainerType.Bag);
            Assert.IsTrue(bagComponent.IsMaxLoad(), "2 件 / 上限 2：这个时候必须判满（边界是 >=）");
        }

        [Test]
        public void AddEquipItem_RegistersByEquipPosition()
        {
            EquipmentsComponent equipmentsComponent = this.Root.GetComponent<EquipmentsComponent>();

            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip); // Weapon = 5

            Item item = equipmentsComponent.GetEquipItemByPosition((ET.Client.EquipPosition) 5);
            Assert.IsNotNull(item, "装备位必须按 ItemConfig.EquipPosition 建索引");
            Assert.AreEqual(11L, item.Id);
            Assert.IsTrue(equipmentsComponent.IsEquipItemByPosition((ET.Client.EquipPosition) 5));
            Assert.IsNotNull(equipmentsComponent.GetItemById(11), "GetItemById 走的是 Children，也要能查到");
        }

        [Test]
        public void AddEquipItem_SamePosition_LogsErrorKeepsFirstButLeaksChild_KnownIssue()
        {
            // 1001 与 1002 的 EquipPosition 都是 5(Weapon)。
            //
            // 已知问题（未修）：ItemHelper.AddItem 的顺序是
            //   1) equipComponent.AddChildWithId<Item>() —— Item 立刻挂成 Children；
            //   2) ItemHelper 再调 AddEquipItem(item)，发现装备位被占 → 只 Log.Error 并 return。
            // 于是被拒绝的那件既不在 EquipItems（按位置索引）里，也<b>没有被移除</b>，留在 Children 上，
            // 只有等 EquipmentsComponent 整体销毁才会被回收。表现：服务器重复下发同一部位装备时，
            // 客户端 Children 会缓慢增长（GetItemById 仍能查到这件不该存在的装备）。
            // 修法建议：AddEquipItem 失败时 Dispose 掉传入的 item（或先判位置再 AddChild）—— 需业务确认，未改动。
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            ItemHelper.AddItem(this.Root, NewItemInfo(12, 1002), ItemContainerType.Equip);

            EquipmentsComponent equipmentsComponent = this.Root.GetComponent<EquipmentsComponent>();

            Assert.AreEqual(1, equipmentsComponent.EquipItems.Count, "同一装备位不允许挂两件");
            Assert.AreEqual(11L, equipmentsComponent.GetEquipItemByPosition((ET.Client.EquipPosition) 5).Id, "保留先穿的那件");
            AssertErrorLogContains("Already equipItem in position", "重复装备同一位置");
            Assert.AreEqual(2, equipmentsComponent.ChildrenCount(), "现状：被拒绝的那件仍挂在 Children 上（已知问题）");
            Assert.AreEqual(12L, equipmentsComponent.GetItemById(12).Id, "现状：它还能被 GetItemById 查到，但不在装备位上");
        }

        [Test]
        public void UnEquipItem_RemovesAndDisposes()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            EquipmentsComponent equipmentsComponent = this.Root.GetComponent<EquipmentsComponent>();
            Item item = equipmentsComponent.GetEquipItemByPosition((ET.Client.EquipPosition) 5);

            Assert.IsTrue(equipmentsComponent.UnEquipItem(item));

            Assert.IsNull(equipmentsComponent.GetEquipItemByPosition((ET.Client.EquipPosition) 5));
            Assert.AreEqual(0, equipmentsComponent.EquipItems.Count);
            Assert.IsTrue(item.IsDisposed);
        }

        [Test]
        public void EquipmentsClear_RemovesAll()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            ItemHelper.AddItem(this.Root, NewItemInfo(12, 1007), ItemContainerType.Equip);
            EquipmentsComponent equipmentsComponent = this.Root.GetComponent<EquipmentsComponent>();
            Assert.AreEqual(2, equipmentsComponent.EquipItems.Count);

            equipmentsComponent.Clear();

            Assert.AreEqual(0, equipmentsComponent.EquipItems.Count);
            Assert.AreEqual(0, equipmentsComponent.ChildrenCount());
        }
    }
}
