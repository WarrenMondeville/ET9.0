using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// UI 窗口注册表契约：<see cref="WindowID"/> ↔ 预制体名 ↔ Dlg 逻辑类，三处必须一致。
    ///
    /// <see cref="UIPathComponent.AwakeCore"/> 是按枚举名拼出来的（"WindowID_Bag" → "DlgBag"），
    /// <see cref="UIComponent"/> 又拿这个拼出来的名字去 <c>Assets/Res/UI/Dlg/{name}.prefab</c> 加载。
    /// 少一个预制体不会编译失败，只会在打开界面时打 "UI prefab load failed" —— 所以这里直接查磁盘。
    /// </summary>
    public class ViewUIPathTests: ClientTestBase
    {
        private const string DlgPrefabDir = "Assets/Res/UI/Dlg";

        private static string PrefabNameOf(WindowID windowID)
        {
            return "Dlg" + windowID.ToString().Split('_')[1];
        }

        private static WindowID[] AllWindowIds()
        {
            Array values = Enum.GetValues(typeof (WindowID));
            WindowID[] result = new WindowID[values.Length];
            values.CopyTo(result, 0);
            return result;
        }

        [Test]
        public void UIPathComponent_MapsEveryWindowIdToDlgName()
        {
            UIPathComponent uiPathComponent = this.Root.AddComponent<UIPathComponent>();

            foreach (WindowID windowID in AllWindowIds())
            {
                string prefabName = PrefabNameOf(windowID);

                Assert.IsTrue(uiPathComponent.WindowPrefabPath.ContainsKey((int) windowID), $"{windowID} 没有登记预制体路径");
                Assert.AreEqual(prefabName, uiPathComponent.WindowPrefabPath[(int) windowID]);

                Assert.IsTrue(uiPathComponent.WindowTypeIdDict.ContainsKey(prefabName), $"{prefabName} 没有登记反查 Id");
                Assert.AreEqual((int) windowID, uiPathComponent.WindowTypeIdDict[prefabName]);
            }
        }

        [Test]
        public void EveryWindowId_ExceptReserved_HasPrefabOnDisk()
        {
            UIPathComponent uiPathComponent = this.Root.AddComponent<UIPathComponent>();
            List<string> missing = new();

            foreach (WindowID windowID in AllWindowIds())
            {
                // Invaild = 0 是哨兵值；MessageBox 是显式保留项（见 WindowId.cs 注释）
                if (windowID == WindowID.WindowID_Invaild || windowID == WindowID.WindowID_MessageBox)
                {
                    continue;
                }

                string prefabName = uiPathComponent.WindowPrefabPath[(int) windowID];
                string path = $"{DlgPrefabDir}/{prefabName}.prefab";
                if (!File.Exists(path))
                {
                    missing.Add($"{windowID} → {path}");
                }
            }

            Assert.AreEqual(0, missing.Count,
                    "以下 WindowID 没有对应预制体，点开界面会走 Log.Error(\"UI prefab load failed\")：\n"
                    + string.Join("\n", missing));
        }

        [Test]
        public void WindowId_MessageBox_StaysReservedWithoutPrefab()
        {
            // 这条是"知识锚点"：如果哪天有人加了 DlgMessageBox.prefab，应该同时补 AUIEvent 处理类，
            // 并把本用例改成与其它窗口一样的常规校验。
            Assert.IsFalse(File.Exists($"{DlgPrefabDir}/DlgMessageBox.prefab"),
                    "DlgMessageBox.prefab 出现了：请确认已补 AUIEvent 处理类，并更新本用例");
        }

        [Test]
        public void EveryDlgPrefabOnDisk_HasWindowId()
        {
            UIPathComponent uiPathComponent = this.Root.AddComponent<UIPathComponent>();
            string[] prefabs = Directory.GetFiles(DlgPrefabDir, "Dlg*.prefab");
            Assert.Greater(prefabs.Length, 0, $"{DlgPrefabDir} 下一个 Dlg 预制体都没有？");

            List<string> orphans = new();
            foreach (string prefab in prefabs)
            {
                string prefabName = Path.GetFileNameWithoutExtension(prefab);
                if (!uiPathComponent.WindowTypeIdDict.ContainsKey(prefabName))
                {
                    orphans.Add(prefabName);
                }
            }

            Assert.AreEqual(0, orphans.Count,
                    "以下预制体没有对应 WindowID（打不开，也没人引用）：" + string.Join(", ", orphans));
        }

        [Test]
        public void GetWindowIdByGeneric_ResolvesEveryDlgLogicType()
        {
            UIPathComponent uiPathComponent = this.Root.AddComponent<UIPathComponent>();
            UIComponent uiComponent = this.Root.AddComponent<UIComponent>();

            MethodInfo getWindowIdByGeneric = typeof (UIComponent).GetMethod("GetWindowIdByGeneric", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(getWindowIdByGeneric, "UIComponent.GetWindowIdByGeneric 不见了，界面的泛型打开方式会失效");

            List<string> bad = new();
            foreach (WindowID windowID in AllWindowIds())
            {
                if (windowID == WindowID.WindowID_Invaild || windowID == WindowID.WindowID_MessageBox)
                {
                    continue;
                }

                // UIComponent.GetWindowIdByGeneric<T> 用的是 typeof(T).Name，也就是必须存在 ET.Client.DlgXxx 这个类
                string dlgTypeName = uiPathComponent.WindowPrefabPath[(int) windowID];
                Type dlgType = ClientTestReflection.ClientViewAssembly.GetType("ET.Client." + dlgTypeName);
                if (dlgType == null)
                {
                    bad.Add($"{windowID}: 找不到逻辑类 ET.Client.{dlgTypeName}");
                    continue;
                }

                object resolved = getWindowIdByGeneric.MakeGenericMethod(dlgType).Invoke(uiComponent, null);
                if ((WindowID) resolved != windowID)
                {
                    bad.Add($"{windowID}: 反查得到 {resolved}");
                }
            }

            Assert.AreEqual(0, bad.Count,
                    "以下 WindowID 的 Dlg 逻辑类缺失或名字对不上（泛型打开会拿不到窗口）：\n" + string.Join("\n", bad));
        }

        [Test]
        public void GetWindowIdByGeneric_UnknownType_LogsErrorAndReturnsInvaild()
        {
            this.Root.AddComponent<UIPathComponent>();
            UIComponent uiComponent = this.Root.AddComponent<UIComponent>();

            WindowID windowId = uiComponent.GetWindowIdByGeneric<UnknownDlgLogic>();

            Assert.AreEqual(WindowID.WindowID_Invaild, windowId, "查不到窗口时返回 Invaild，不能抛");
            AssertErrorLogContains("is not have any windowId", "未知 Dlg 类型");
        }

        [Test]
        public void UIPathComponent_Instance_IsSetOnAwakeAndClearedOnDestroy()
        {
            UIPathComponent uiPathComponent = this.Root.AddComponent<UIPathComponent>();
            Assert.AreSame(uiPathComponent, UIPathComponent.Instance, "Awake 里必须设静态 Instance（UIComponent 依赖它）");

            this.Root.RemoveComponent<UIPathComponent>();

            Assert.IsNull(UIPathComponent.Instance, "Destroy 里必须清空，否则重启/重进会用旧表");
        }

        /// <summary>只用于验证"未知类型"分支的空 Dlg 逻辑。</summary>
        private class UnknownDlgLogic: Entity
        {
        }
    }
}
