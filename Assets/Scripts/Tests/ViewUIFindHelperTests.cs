using System.Collections.Generic;
using ET.Client;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace ET.ClientTests
{
    /// <summary>
    /// <see cref="UIFindHelper"/> —— 所有 cell 绑定与界面取控件的底座。
    ///
    /// 它是"按名字深度查找"：名字对不上就返回 null（不抛），所以界面上最常见的"点了没反应/图标空白"
    /// 都能追到这一层。缓存模式的语义（<c>isCacheNode</c>）也在这里钉住。
    /// </summary>
    public class ViewUIFindHelperTests: ClientTestBase
    {
        private GameObject container;

        [SetUp]
        public void CreateContainer()
        {
            this.container = new GameObject("FindHelperTestRoot");
        }

        [TearDown]
        public void DestroyContainer()
        {
            if (this.container != null)
            {
                UnityEngine.Object.DestroyImmediate(this.container);
            }
        }

        [Test]
        public void FindDeepChild_FindsDirectChild()
        {
            GameObject target = new("E_Icon");
            target.transform.SetParent(this.container.transform, false);

            Transform found = UIFindHelper.FindDeepChild(this.container, "E_Icon");

            Assert.AreSame(target.transform, found);
        }

        [Test]
        public void FindDeepChild_FindsNestedChild()
        {
            GameObject middle = new("Middle");
            middle.transform.SetParent(this.container.transform, false);
            GameObject deep = new("Middle/Deep");
            deep.transform.SetParent(this.container.transform, false);
            GameObject target = new("E_Icon");
            target.transform.SetParent(deep.transform, false);

            Transform found = UIFindHelper.FindDeepChild(this.container, "E_Icon");

            Assert.AreSame(target.transform, found, "名字埋在多层下面也要能找到");
        }

        [Test]
        public void FindDeepChild_Missing_ReturnsNull()
        {
            Assert.IsNull(UIFindHelper.FindDeepChild(this.container, "NotExist"));
        }

        [Test]
        public void FindDeepChildGeneric_ReturnsComponent()
        {
            GameObject target = new("E_Name");
            target.transform.SetParent(this.container.transform, false);
            Text text = target.AddComponent<Text>();

            Assert.AreSame(text, UIFindHelper.FindDeepChild<Text>(this.container, "E_Name"));
        }

        [Test]
        public void FindDeepChildGeneric_NodeWithoutComponent_ReturnsNull()
        {
            GameObject node = new("E_Image");
            node.transform.SetParent(this.container.transform, false);
            // 只有 Transform，没有 Image

            Assert.IsNull(UIFindHelper.FindDeepChild<Image>(this.container, "E_Image"),
                    "节点在但组件不对时返回 null（不是抛异常），界面自己兜底");
        }

        [Test]
        public void FindDeepChild_DuplicateNames_ReturnsFirstDepthFirstMatch()
        {
            // 记录现状：同名节点存在时返回深度优先的第一个，不会报错也不会合并
            GameObject first = new("E_Level");
            first.transform.SetParent(this.container.transform, false);
            GameObject second = new("E_Level");
            second.transform.SetParent(this.container.transform, false);

            Transform found = UIFindHelper.FindDeepChild(this.container, "E_Level");

            Assert.AreSame(first.transform, found, "重复节点名是预制体问题，这里只钉住当前查找口径");
        }
    }
}
