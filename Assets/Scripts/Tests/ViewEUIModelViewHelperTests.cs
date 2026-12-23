using System.Collections.Generic;
using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// <see cref="EUIModelViewHelper.AddUIScrollItems{K,T}"/> —— 所有列表界面的"建 N 个 cell"入口。
    ///
    /// 它有三个容易踩的点，都在这里钉住：
    ///   1. 返回值是<b>新/旧字典</b>，调用方必须接住（<c>this.XxxItems = this.AddUIScrollItems(...)</c>）；
    ///   2. count &lt;= 0 时不清空、原样返回；
    ///   3. count &gt; 0 时会把旧 cell 全部 Dispose 再重建，但循环写的是 <c>i &lt;= count</c> —— 实际建 count + 1 个。
    /// </summary>
    public class ViewEUIModelViewHelperTests: ClientTestBase
    {
        /// <summary>只是为了让扩展方法有 <c>IUILogic</c> 宿主，真实场景里是 DlgBag 这类界面逻辑。</summary>
        public class TestUILogicEntity: Entity, IUILogic
        {
        }

        [Test]
        public void AddUIScrollItems_NullDictionary_ZeroCount_ReturnsEmptyNotNull()
        {
            TestUILogicEntity logic = this.Root.AddChild<TestUILogicEntity>();

            Dictionary<int, Scroll_Item_rank> items = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(null, 0);

            Assert.IsNotNull(items, "传入 null 且 count<=0 时也要返回可用字典，调用方不该再判空");
            Assert.AreEqual(0, items.Count);
        }

        [Test]
        public void AddUIScrollItems_ZeroCount_KeepsExistingItems()
        {
            TestUILogicEntity logic = this.Root.AddChild<TestUILogicEntity>();
            Dictionary<int, Scroll_Item_rank> items = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(null, 2);
            int before = items.Count;

            Dictionary<int, Scroll_Item_rank> same = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(items, 0);

            Assert.AreSame(items, same, "count<=0 时原样返回，不重建");
            Assert.AreEqual(before, same.Count, "count<=0 时不能清掉已有的 cell");
        }

        [Test]
        public void AddUIScrollItems_CreatesCountPlusOneItems_KnownOffByOne()
        {
            // 已知行为（潜在越界）：循环条件是 i <= count，所以传 3 会建 0..3 共 4 个。
            // 对 DlgBag 这类"再 SetVisible(true, count)"的用法暂时无害（多出来的不显示），
            // 但如果有人按 items.Count 取最后一个 cell 就会拿到不存在的下标。
            TestUILogicEntity logic = this.Root.AddChild<TestUILogicEntity>();

            Dictionary<int, Scroll_Item_rank> items = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(null, 3);

            Assert.AreEqual(4, items.Count, "当前实现建 count + 1 个；若这里变成 3 说明已修，请同步改注释");
            Assert.IsTrue(items.ContainsKey(0));
            Assert.IsTrue(items.ContainsKey(3));
        }

        [Test]
        public void AddUIScrollItems_RecreateDetachesOldItems()
        {
            TestUILogicEntity logic = this.Root.AddChild<TestUILogicEntity>();
            Dictionary<int, Scroll_Item_rank> items = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(null, 1);
            Scroll_Item_rank oldItem = items[0];
            long oldItemId = oldItem.Id;
            int childrenBefore = logic.ChildrenCount();

            Dictionary<int, Scroll_Item_rank> rebuilt = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(items, 1);

            Assert.AreSame(items, rebuilt, "非 null 字典是原地清空后复用，不换对象");
            // 这里不能断言 oldItem.IsDisposed：cell 是走对象池建的，Dispose 之后可能立刻被复用来建新 cell，
            // 同一个对象又"活"了。真正要保证的不变量是"旧 cell 已经从父节点摘掉、Children 不会累积"。
            Assert.IsNull(logic.GetChild<Scroll_Item_rank>(oldItemId), "旧 cell 必须从父节点摘掉，否则越积越多");
            Assert.AreEqual(childrenBefore, logic.ChildrenCount(), "重建后 Children 数量应与重建前一致");
            Assert.IsFalse(rebuilt[0].IsDisposed, "重建出来的 cell 应该是可用的");
        }

        [Test]
        public void AddUIScrollItems_ItemsAreChildrenOfLogic()
        {
            TestUILogicEntity logic = this.Root.AddChild<TestUILogicEntity>();
            int before = logic.ChildrenCount();

            Dictionary<int, Scroll_Item_rank> items = logic.AddUIScrollItems<TestUILogicEntity, Scroll_Item_rank>(null, 1);

            Assert.AreEqual(2, items.Count);
            Assert.AreEqual(before + 2, logic.ChildrenCount(), "cell 必须挂在界面逻辑节点下");
            foreach (Scroll_Item_rank item in items.Values)
            {
                Assert.AreSame(logic, item.Parent, "cell 必须挂在界面逻辑节点下，跟着界面一起销毁");
            }
        }
    }
}
