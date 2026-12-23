using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 红点逻辑层（<see cref="RedDotComponent"/>）。
    ///
    /// 只测"逻辑节点"这一半：父/子节点关系、保留计数（RetainCount）如何沿父链传播、数量（RetainViewCount）如何聚合。
    /// 显示层（<see cref="RedDotMonoView"/> + 对象池）需要真实 UI 与 YooAsset，属于 PlayMode / 联调范畴，
    /// 这里不碰——好在 <c>UpdateLogicNodeRetainCount</c> 只在 <c>RedDotMonoViewDict</c> 有对应项时才去取对象。
    ///
    /// 生产拓扑来自 <c>AfterCreateClientScene_AddComponent</c>：
    /// Root → Role / Forge / Task / UpLevelButton / AddAttribute（见 ClientTestHost.AddRedDot）。
    /// </summary>
    public class ViewRedDotTests: ClientTestBase
    {
        private static readonly string[] RootChildren = { "Role", "Forge", "Task", "UpLevelButton", "AddAttribute" };

        [Test]
        public void ProductionTopology_IsRegisteredAsOneParentWithFiveLeaves()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            Assert.IsTrue(redDotComponent.RedDotNodeParentsDict.ContainsKey("Root"));
            Assert.AreEqual(RootChildren.Length, redDotComponent.RedDotNodeParentsDict["Root"].Count);

            Assert.IsFalse(redDotComponent.IsLeafNode("Root"), "Root 是父节点");
            foreach (string child in RootChildren)
            {
                Assert.IsTrue(redDotComponent.IsLeafNode(child), $"{child} 应该是叶子节点");
                Assert.AreEqual("Root", redDotComponent.ToParentDict[child]);
                Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount[child], "初始都不该是亮着的");
            }
        }

        [Test]
        public void IsLeafNode_UnknownTarget_IsLeaf()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            Assert.IsTrue(redDotComponent.IsLeafNode("NotExist"), "没注册过的节点按叶子处理（后续 Show 会报错但不崩）");
        }

        [Test]
        public void AddRedDotNode_DuplicateTarget_LogsErrorAndKeepsOriginalParent()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.AddRedDotNode("Other", "Role", false);

            AssertErrorLogContains("already exist", "重复添加同一个红点目标");
            Assert.AreEqual("Root", redDotComponent.ToParentDict["Role"], "重复添加不能改掉原来的父子关系");
        }

        [Test]
        public void AddRedDotNode_EmptyTargetOrParent_LogsError()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.AddRedDotNode("Root", null, false);
            redDotComponent.AddRedDotNode(null, "NewNode", false);

            AssertErrorLogContains("target is null", "空 target");
            AssertErrorLogContains("parent is null", "空 parent");
            Assert.IsFalse(redDotComponent.ToParentDict.ContainsKey("NewNode"), "非法节点不该进表");
        }

        [Test]
        public void ShowRedDotNode_Leaf_RaisesCountersAlongParentChain()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            Assert.IsTrue(redDotComponent.ShowRedDotNode("Role"));

            Assert.AreEqual(1, redDotComponent.RedDotNodeRetainCount["Role"]);
            Assert.AreEqual(1, redDotComponent.RedDotNodeRetainCount["Root"], "父节点的计数要跟着涨，否则主界面红点不亮");
        }

        [Test]
        public void ShowRedDotNode_TwoChildren_ParentCountsSum()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.ShowRedDotNode("Role");
            redDotComponent.ShowRedDotNode("Task");
            Assert.AreEqual(2, redDotComponent.RedDotNodeRetainCount["Root"]);

            redDotComponent.HideRedDotNode("Role");
            Assert.AreEqual(1, redDotComponent.RedDotNodeRetainCount["Root"], "隐藏一个后父节点还剩一个");

            redDotComponent.HideRedDotNode("Task");
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Root"]);
        }

        [Test]
        public void ShowRedDotNode_Twice_LogsErrorAndDoesNotDoubleCount()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.ShowRedDotNode("Role");
            redDotComponent.ShowRedDotNode("Role");

            AssertErrorLogContains("RetainCount is already one", "重复点亮同一个红点");
            Assert.AreEqual(1, redDotComponent.RedDotNodeRetainCount["Role"], "计数不能变成 2");
            Assert.AreEqual(1, redDotComponent.RedDotNodeRetainCount["Root"]);
        }

        [Test]
        public void ShowRedDotNode_ParentNode_IsRefused()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            Assert.IsFalse(redDotComponent.ShowRedDotNode("Root"));
            AssertErrorLogContains("can not show parent node", "直接点亮父节点");
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Root"], "被拒绝后计数不变");
        }

        [Test]
        public void HideRedDotNode_WhenNotShown_LogsErrorAndKeepsZero()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.HideRedDotNode("Role");

            AssertErrorLogContains("is not show status", "隐藏一个本来就没亮的红点");
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Role"]);
        }

        [Test]
        public void RedDotHelper_WithoutComponent_LogsErrorInsteadOfThrowing()
        {
            // 界面在 RedDotComponent 还没挂上时调红点（时序问题）应该只报错，不应该崩
            Assert.IsNull(this.Root.GetComponent<RedDotComponent>());

            Assert.IsFalse(RedDotHelper.ShowRedDotNode(this.Root, "Task"));
            Assert.IsFalse(RedDotHelper.HideRedDotNode(this.Root, "Task"));
            Assert.IsFalse(RedDotHelper.IsLogicAlreadyShow(this.Root, "Task"));

            AssertErrorLogContains("redDotComponent is not exist", "没有 RedDotComponent 时调红点");
        }

        [Test]
        public void RedDotHelper_ShowHide_DelegatesToComponent()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            Assert.IsFalse(RedDotHelper.IsLogicAlreadyShow(this.Root, "Task"));
            Assert.IsTrue(RedDotHelper.ShowRedDotNode(this.Root, "Task"));
            Assert.IsTrue(RedDotHelper.IsLogicAlreadyShow(this.Root, "Task"), "点亮之后再查应该是已点亮");

            Assert.IsFalse(RedDotHelper.ShowRedDotNode(this.Root, "Task"), "已经亮了就不再重复点（helper 前置判断）");
            Assert.IsTrue(RedDotHelper.HideRedDotNode(this.Root, "Task"));
            Assert.IsFalse(RedDotHelper.HideRedDotNode(this.Root, "Task"), "已经灭了就不再重复隐藏");

            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Task"]);
            AssertNoErrorLog("helper 的幂等前置判断（不应该走到组件层报错）");
        }

        [Test]
        public void RefreshRedDotViewCount_AggregatesSumToParent()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.RefreshRedDotViewCount("Role", 3);
            Assert.AreEqual(3, redDotComponent.RetainViewCount["Role"]);
            Assert.AreEqual(3, redDotComponent.RetainViewCount["Root"], "父节点显示的数字应该是子节点之和");

            redDotComponent.RefreshRedDotViewCount("Task", 2);
            Assert.AreEqual(5, redDotComponent.RetainViewCount["Root"]);

            redDotComponent.RefreshRedDotViewCount("Role", 0);
            Assert.AreEqual(2, redDotComponent.RetainViewCount["Root"], "改成 0 后父节点要重算，不能累加残留");
        }

        [Test]
        public void RefreshRedDotViewCount_ParentNode_IsRefused()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.RefreshRedDotViewCount("Root", 9);

            AssertErrorLogContains("can not refresh parent node", "直接改父节点数字");
        }

        [Test]
        public void RemoveRedDotNode_RemovesLeafAndCollapsesEmptyParent()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            foreach (string child in RootChildren)
            {
                redDotComponent.ShowRedDotNode(child);
            }

            redDotComponent.RemoveRedDotNode("Role");

            Assert.IsFalse(redDotComponent.ToParentDict.ContainsKey("Role"));
            Assert.IsFalse(redDotComponent.RedDotNodeParentsDict["Root"].Contains("Role"));
            Assert.IsTrue(redDotComponent.RedDotNodeParentsDict.ContainsKey("Root"), "还有兄弟节点，父节点要留着");
            Assert.AreEqual(RootChildren.Length - 1, redDotComponent.RedDotNodeRetainCount["Root"], "移除一个亮着的节点，父计数要减 1");

            for (int i = 1; i < RootChildren.Length; ++i)
            {
                redDotComponent.RemoveRedDotNode(RootChildren[i]);
            }

            Assert.IsFalse(redDotComponent.RedDotNodeParentsDict.ContainsKey("Root"), "子节点全移除后父节点也要收掉，否则会残留空父节点");
            Assert.IsFalse(redDotComponent.RedDotNodeNeedShowSet.Contains("Root"));
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Root"]);
        }

        [Test]
        public void RemoveRedDotNode_MiddleNode_IsRefused()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            // 把 Role 变成"既是子节点又是父节点"的中间节点
            redDotComponent.AddRedDotNode("Role", "RoleDetail", false);

            redDotComponent.RemoveRedDotNode("Role");

            AssertErrorLogContains("can not remove parent node", "移除中间节点");
            Assert.IsTrue(redDotComponent.ToParentDict.ContainsKey("Role"), "中间节点不能被移除");
            Assert.IsTrue(redDotComponent.RedDotNodeParentsDict.ContainsKey("Role"));
            Assert.IsTrue(redDotComponent.ToParentDict.ContainsKey("RoleDetail"));
        }

        [Test]
        public void RemoveRedDotNode_TopParent_IsSilentNoOp()
        {
            // 容易误解的一点：ToParentDict 只登记"有父节点的目标"，根节点 Root 自己没有父节点，
            // 所以 RemoveRedDotNode("Root") 在第一个 TryGetValue 就返回了 —— 既不报错、也不删任何东西。
            // 真正的"不许删父节点"保护只对中间节点生效（见上一条用例）。
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.RemoveRedDotNode("Root");

            AssertNoErrorLog("移除没有父节点的根节点");
            Assert.IsTrue(redDotComponent.RedDotNodeParentsDict.ContainsKey("Root"));
            Assert.IsTrue(redDotComponent.ToParentDict.ContainsKey("Role"));
        }

        [Test]
        public void RemoveRedDotNode_UnknownTarget_IsNoOp()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);

            redDotComponent.RemoveRedDotNode("NotExist");

            AssertNoErrorLog("移除不存在的红点节点应该是静默 no-op");
        }

        [Test]
        public void Destroy_ClearsAllDictionaries()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            redDotComponent.ShowRedDotNode("Task");

            this.Root.RemoveComponent<RedDotComponent>();

            Assert.AreEqual(0, redDotComponent.RedDotNodeParentsDict.Count);
            Assert.AreEqual(0, redDotComponent.ToParentDict.Count);
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount.Count);
            Assert.AreEqual(0, redDotComponent.RedDotNodeNeedShowSet.Count);
            Assert.AreEqual(0, redDotComponent.RetainViewCount.Count);
        }
    }
}
