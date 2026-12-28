using Lemon.Client;
using Xunit;

namespace Lemon.ClientTests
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

        [Fact]
        public void AddItem_ToBag_RegistersInIdAndTypeContainers()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001, 2), ItemContainerType.Bag);

            Item item = bagNode.GetItemById(1);
            Assert.NotNull(item);
            Assert.Equal(1001, item.ConfigId);
            Assert.Equal(2, item.Quality);
            Assert.Equal(1, bagNode.GetItemCountByType(ItemType.Weapon));
            Assert.Same(bagNode, item.Parent);
        }

        [Fact]
        public void AddItem_GroupsByConfigType()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag); // Type=0 武器
            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1005), ItemContainerType.Bag); // Type=1 防具
            ItemHelper.AddItem(this.Root, NewItemInfo(3, 1009), ItemContainerType.Bag); // Type=2 戒指
            ItemHelper.AddItem(this.Root, NewItemInfo(4, 1013), ItemContainerType.Bag); // Type=3 道具

            Assert.Equal(1, bagNode.GetItemCountByType(ItemType.Weapon));
            Assert.Equal(1, bagNode.GetItemCountByType(ItemType.Armor));
            Assert.Equal(1, bagNode.GetItemCountByType(ItemType.Ring));
            Assert.Equal(1, bagNode.GetItemCountByType(ItemType.Prop));

            Assert.Single(bagNode.GetItemsByType(ItemType.Prop));
            Assert.Equal(4, bagNode.ChildrenCount());
        }

        [Fact]
        public void RemoveItem_ClearsBothContainers_AndDisposes()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            Item item = bagNode.GetItemById(1);

            bagNode.RemoveItem(item);

            Assert.Null(bagNode.GetItemById(1));
            Assert.Equal(0, bagNode.GetItemCountByType(ItemType.Weapon));
            Assert.True(item.IsDisposed, "被移除的 Item 必须销毁，否则会漏在 Children 里");
        }

        [Fact]
        public void Clear_RemovesEverything()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1002), ItemContainerType.Bag);
            Assert.Equal(2, bagNode.ChildrenCount());

            bagNode.Clear();

            Assert.Equal(0, bagNode.ChildrenCount());
            Assert.Null(bagNode.GetItemById(1));
            Assert.Equal(0, bagNode.GetItemCountByType(ItemType.Weapon));
        }

        [Fact]
        public void ItemHelper_RemoveItemById_UsesContainerType()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);

            ItemHelper.RemoveItemById(this.Root, 1, ItemContainerType.Bag);

            Assert.Null(this.Root.GetNode<BagNode>().GetItemById(1));
            Assert.Null(ItemHelper.GetItem(this.Root, 1, ItemContainerType.Bag));
        }

        [Fact]
        public void IsMaxLoad_UsesMyUnitNumericCapcity()
        {
            // 阈值来自"我的单位"的 NumericType.MaxBagCapcity（默认配表 200），不是写死的常量
            Unit unit = ClientTestHost.CreateMyUnit(this.Root);
            NumericNode numericNode = unit.GetNode<NumericNode>();
            numericNode.SetNoEvent(NumericType.MaxBagCapcity, 2);

            BagNode bagNode = this.Root.GetNode<BagNode>();
            Assert.False(bagNode.IsMaxLoad(), "0 件 / 上限 2：不该满");

            ItemHelper.AddItem(this.Root, NewItemInfo(1, 1001), ItemContainerType.Bag);
            Assert.False(bagNode.IsMaxLoad(), "1 件 / 上限 2：不该满");

            ItemHelper.AddItem(this.Root, NewItemInfo(2, 1002), ItemContainerType.Bag);
            Assert.True(bagNode.IsMaxLoad(), "2 件 / 上限 2：这个时候必须判满（边界是 >=）");
        }

        [Fact]
        public void AddEquipItem_RegistersByEquipPosition()
        {
            EquipmentsNode equipmentsNode = this.Root.GetNode<EquipmentsNode>();

            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip); // Weapon = 5

            Item item = equipmentsNode.GetEquipItemByPosition((Lemon.Client.EquipPosition) 5);
            Assert.NotNull(item);
            Assert.Equal(11L, item.Id);
            Assert.True(equipmentsNode.IsEquipItemByPosition((Lemon.Client.EquipPosition) 5));
            Assert.NotNull(equipmentsNode.GetItemById(11));
        }

        [Fact]
        public void AddEquipItem_SamePosition_LogsErrorKeepsFirstButLeaksChild_KnownIssue()
        {
            // 1001 与 1002 的 EquipPosition 都是 5(Weapon)。
            //
            // 已知问题（未修）：ItemHelper.AddItem 的顺序是
            //   1) equipNode.AddChildWithId<Item>() —— Item 立刻挂成 Children；
            //   2) ItemHelper 再调 AddEquipItem(item)，发现装备位被占 → 只 Log.Error 并 return。
            // 于是被拒绝的那件既不在 EquipItems（按位置索引）里，也<b>没有被移除</b>，留在 Children 上，
            // 只有等 EquipmentsNode 整体销毁才会被回收。表现：服务器重复下发同一部位装备时，
            // 客户端 Children 会缓慢增长（GetItemById 仍能查到这件不该存在的装备）。
            // 修法建议：AddEquipItem 失败时 Dispose 掉传入的 item（或先判位置再 AddChild）—— 需业务确认，未改动。
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            ItemHelper.AddItem(this.Root, NewItemInfo(12, 1002), ItemContainerType.Equip);

            EquipmentsNode equipmentsNode = this.Root.GetNode<EquipmentsNode>();

            Assert.Single(equipmentsNode.EquipItems);
            Assert.Equal(11L, equipmentsNode.GetEquipItemByPosition((Lemon.Client.EquipPosition) 5).Id);
            AssertErrorLogContains("Already equipItem in position", "重复装备同一位置");
            Assert.Equal(2, equipmentsNode.ChildrenCount());
            Assert.Equal(12L, equipmentsNode.GetItemById(12).Id);
        }

        [Fact]
        public void UnEquipItem_RemovesAndDisposes()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            EquipmentsNode equipmentsNode = this.Root.GetNode<EquipmentsNode>();
            Item item = equipmentsNode.GetEquipItemByPosition((Lemon.Client.EquipPosition) 5);

            Assert.True(equipmentsNode.UnEquipItem(item));

            Assert.Null(equipmentsNode.GetEquipItemByPosition((Lemon.Client.EquipPosition) 5));
            Assert.Empty(equipmentsNode.EquipItems);
            Assert.True(item.IsDisposed);
        }

        [Fact]
        public void EquipmentsClear_RemovesAll()
        {
            ItemHelper.AddItem(this.Root, NewItemInfo(11, 1001), ItemContainerType.Equip);
            ItemHelper.AddItem(this.Root, NewItemInfo(12, 1007), ItemContainerType.Equip);
            EquipmentsNode equipmentsNode = this.Root.GetNode<EquipmentsNode>();
            Assert.Equal(2, equipmentsNode.EquipItems.Count);

            equipmentsNode.Clear();

            Assert.Empty(equipmentsNode.EquipItems);
            Assert.Equal(0, equipmentsNode.ChildrenCount());
        }
    }
}
