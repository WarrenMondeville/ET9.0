using System;
using System.Collections.Generic;
using System.Reflection;
using ET.Client;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ET.ClientTests
{
    /// <summary>
    /// 列表 cell 的绑定契约（<c>Scroll_Item_*</c>）。
    ///
    /// 这些类的 getter 全是 <c>UIFindHelper.FindDeepChild(..., "E_Xxx")</c>：Node 名字和属性名必须一一对应，
    /// 名字改了不会编译失败，只会在运行期拿到 null，然后界面静默不显示（或者 Log.Error 一句）。
    /// 这里用临时拼出来的 GameObject 层级验证"按名字找得到 / 找不到时返回 null 不抛 / 缓存模式生效"。
    ///
    /// 真实预制体与真实 UI 的联调仍然要靠 PlayMode，这部分不在这里伪造。
    /// </summary>
    public class ViewScrollItemBindingTests: ClientTestBase
    {
        private GameObject container;

        [SetUp]
        public void CreateContainer()
        {
            this.container = new GameObject("ScrollItemTestRoot");
        }

        [TearDown]
        public void DestroyContainer()
        {
            if (this.container != null)
            {
                UnityEngine.Object.DestroyImmediate(this.container);
            }
        }

        private GameObject AddNode(string name, Type componentType)
        {
            GameObject go = new(name);
            go.transform.SetParent(this.container.transform, false);
            if (componentType != null)
            {
                go.AddComponent(componentType);
            }

            return go;
        }

        [Test]
        public void Scroll_Item_rank_ResolvesAllWidgetsByNodeName()
        {
            GameObject rankOrder = this.AddNode("E_RankOrder", typeof (TextMeshProUGUI));
            GameObject name = this.AddNode("E_Name", typeof (TextMeshProUGUI));
            GameObject level = this.AddNode("E_Level", typeof (TextMeshProUGUI));

            Scroll_Item_rank item = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(this.container.transform);

            Assert.AreSame(rankOrder.GetComponent<TextMeshProUGUI>(), item.E_RankOrderText);
            Assert.AreSame(name.GetComponent<TextMeshProUGUI>(), item.E_NameText);
            Assert.AreSame(level.GetComponent<TextMeshProUGUI>(), item.E_LevelText);
            AssertNoErrorLog("正常绑定");
        }

        [Test]
        public void Scroll_Item_rank_FindsNestedNode_NotJustDirectChild()
        {
            // UIFindHelper 是深度查找，预制体里节点常常埋在容器下面
            GameObject wrapper = this.AddNode("Content", null);
            GameObject level = new("E_Level");
            level.transform.SetParent(wrapper.transform, false);
            level.AddComponent<TextMeshProUGUI>();

            Scroll_Item_rank item = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(this.container.transform);

            Assert.AreSame(level.GetComponent<TextMeshProUGUI>(), item.E_LevelText);
        }

        [Test]
        public void Scroll_Item_rank_MissingNode_ReturnsNullWithoutThrowing()
        {
            this.AddNode("E_Name", typeof (TextMeshProUGUI));
            // E_RankOrder / E_Level 故意不建

            Scroll_Item_rank item = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(this.container.transform);

            Assert.IsNull(item.E_RankOrderText, "节点缺失应该返回 null，让界面自己决定怎么兜底");
            Assert.IsNotNull(item.E_NameText);
        }

        [Test]
        public void Scroll_Item_rank_NullTransform_LogsErrorAndReturnsNull()
        {
            Scroll_Item_rank item = ObjectPool.Fetch<Scroll_Item_rank>(false);
            // 故意不 BindTrans

            Assert.IsNull(item.E_NameText);
            Assert.IsNull(item.E_RankOrderText);
            AssertErrorLogContains("uiTransform is null", "未绑定 Transform 时取控件");
        }

        [Test]
        public void Scroll_Item_rank_CacheMode_KeepsFirstResolvedReference()
        {
            GameObject level = this.AddNode("E_Level", typeof (TextMeshProUGUI));
            TextMeshProUGUI levelText = level.GetComponent<TextMeshProUGUI>();

            // 缓存模式：解析一次后记住引用，节点改名也还是同一个组件（走的是缓存，不是重新 Find）
            Scroll_Item_rank cached = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(this.container.transform);
            cached.SetCacheMode(true);
            Assert.AreSame(levelText, cached.E_LevelText);
            level.name = "RenamedInCacheMode";
            Assert.AreSame(levelText, cached.E_LevelText, "缓存模式下不该重新按名字找");

            // 非缓存模式：每次都按名字找，改名后就找不到了
            GameObject otherRoot = new("OtherRoot");
            otherRoot.transform.SetParent(this.container.transform, false);
            GameObject otherLevel = new("E_Level");
            otherLevel.transform.SetParent(otherRoot.transform, false);
            TextMeshProUGUI otherText = otherLevel.AddComponent<TextMeshProUGUI>();

            Scroll_Item_rank noCache = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(otherRoot.transform);
            Assert.AreSame(otherText, noCache.E_LevelText);
            otherLevel.name = "RenamedNoCache";
            Assert.IsNull(noCache.E_LevelText, "非缓存模式每帧都重新 Find，改名后应返回 null");
        }

        [Test]
        public void Scroll_Item_bagItem_ResolvesGraphicAndButtonWidgets()
        {
            GameObject select = this.AddNode("E_Select", typeof (Image));
            GameObject quality = this.AddNode("E_Quality", typeof (Image));
            quality.AddComponent<Button>();
            GameObject icon = this.AddNode("E_Icon", typeof (Image));

            Scroll_Item_bagItem item = ObjectPool.Fetch<Scroll_Item_bagItem>(false).BindTrans(this.container.transform);

            Assert.AreSame(select.GetComponent<Image>(), item.E_SelectImage);
            Assert.AreSame(quality.GetComponent<Image>(), item.E_QualityImage, "E_Quality 上同时挂了 Image，取 Image 要拿到它");
            Assert.AreSame(quality.GetComponent<Button>(), item.E_QualityButton, "E_Quality 上同时挂了 Button");
            Assert.AreSame(icon.GetComponent<Image>(), item.E_IconImage);
            AssertNoErrorLog("背包格子绑定");
        }

        [Test]
        public void DestroyWidget_ClearsReferences_AndSubsequentGetterLogsError()
        {
            this.AddNode("E_Name", typeof (TextMeshProUGUI));
            Scroll_Item_rank item = ObjectPool.Fetch<Scroll_Item_rank>(false).BindTrans(this.container.transform);
            Assert.IsNotNull(item.E_NameText);

            item.DestroyWidget();
            ClientTestHost.ClearLog();

            Assert.IsNull(item.E_NameText, "DestroyWidget 之后 uiTransform 置空，getter 只能返回 null");
            AssertErrorLogContains("uiTransform is null", "DestroyWidget 之后继续取控件");
        }

        [Test]
        public void EveryScrollItemWidget_IsNamedWithE_Convention()
        {
            // 约定：cell 上暴露给逻辑层的控件属性统一叫 E_Xxx，且节点同名。
            // 新增 cell 时如果忘了这个约定，界面维护成本会指数上升，所以直接卡住。
            //
            // 例外：仓库里已有的 Demo/测试界面 cell（Scroll_Item_serverTest、Item_Level 里的
            // EI_serverTestImage / EButton_*）用的是另一套命名，属于历史遗留的测试界面，
            // 本次不顺手改（改了要同步预制体节点名）。新代码不要再走 EI_/EButton_ 前缀。
            List<string> bad = new();

            foreach (Type itemType in ClientTestReflection.ScrollItemTypes())
            {
                if (IsDemoOrTestCell(itemType.Name))
                {
                    continue;
                }

                foreach (PropertyInfo property in itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    bool isWidget = typeof (Graphic).IsAssignableFrom(property.PropertyType)
                            || typeof (Button).IsAssignableFrom(property.PropertyType)
                            || typeof (Transform).IsAssignableFrom(property.PropertyType);
                    if (!isWidget)
                    {
                        continue;
                    }

                    if (IsDemoOrTestCell(property.Name))
                    {
                        continue;
                    }

                    if (!property.Name.StartsWith("E_", StringComparison.Ordinal))
                    {
                        bad.Add($"{itemType.Name}.{property.Name}");
                    }
                }
            }

            Assert.AreEqual(0, bad.Count, "以下 cell 控件属性没有按 E_Xxx 约定命名：\n" + string.Join("\n", bad));
        }

        /// <summary>Demo / 测试用 cell（名字里带 test），历史命名不统一，不纳入本篇约定。</summary>
        private static bool IsDemoOrTestCell(string name)
        {
            return name.IndexOf("test", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        [Test]
        public void EveryScrollItemType_IsDisposableEntity()
        {
            // 列表 cell 走对象池，必须实现 IDestroy 才会有 DestroyWidget 清理；
            // 否则复用时会带着上一个 Item 的引用（典型表现：图标/文字串行）。
            List<string> bad = new();

            foreach (Type itemType in ClientTestReflection.ScrollItemTypes())
            {
                if (!typeof (IDestroy).IsAssignableFrom(itemType))
                {
                    bad.Add(itemType.Name);
                }
            }

            Assert.AreEqual(0, bad.Count, "以下 cell 没实现 IDestroy，出池复用会串数据：" + string.Join(", ", bad));
        }
    }
}
