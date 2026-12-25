using System;
using System.Collections.Generic;
using ET.GodotClient;
using Godot;

namespace ET.Client
{
    public static class EUIRootHelper
    {
        public static Control GetTargetRoot(UIWindowType type)
        {
            GlobalComponent global = GlobalComponent.Instance;
            if (global == null)
            {
                return null;
            }
            switch (type)
            {
                case UIWindowType.Normal:
                    return global.NormalRoot;
                case UIWindowType.Fixed:
                    return global.FixedRoot;
                case UIWindowType.PopUp:
                    return global.PopUpRoot;
                case UIWindowType.Other:
                    return global.OtherRoot;
                default:
                    Log.Error($"uiroot type is error: {type}");
                    return null;
            }
        }
    }

    public partial class UIComponent : Entity, IAwake, IDestroy
    {
        public HashSet<WindowID> LoadingWindows = new HashSet<WindowID>();
        public List<WindowID> VisibleWindowsQueue = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> AllWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public List<WindowID> UIBaseWindowlistCached = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> VisibleWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public Stack<WindowID> HideWindowsStack = new Stack<WindowID>();

        public void Awake()
        {
            this.AllWindowsDic.Clear();
            this.VisibleWindowsDic.Clear();
            this.VisibleWindowsQueue.Clear();
            this.HideWindowsStack.Clear();
            this.LoadingWindows.Clear();
        }

        public bool IsWindowVisible(WindowID id)
        {
            return this.VisibleWindowsDic.ContainsKey((int)id);
        }

        public void HideLastWindows()
        {
            if (this.VisibleWindowsQueue.Count <= 0)
            {
                return;
            }
            WindowID windowID = this.VisibleWindowsQueue[this.VisibleWindowsQueue.Count - 1];
            if (!this.IsWindowVisible(windowID))
            {
                return;
            }
            this.HideWindow(windowID);
        }

        public void CloseLastWindows()
        {
            if (this.VisibleWindowsQueue.Count <= 0)
            {
                return;
            }
            WindowID windowID = this.VisibleWindowsQueue[this.VisibleWindowsQueue.Count - 1];
            if (!this.IsWindowVisible(windowID))
            {
                return;
            }
            this.CloseWindow(windowID);
        }

        public async ETTask ShowWindowAsync(WindowID id, WindowID preWindowID = WindowID.WindowID_Invaild, ShowWindowData showData = null)
        {
            try
            {
                if (this.LoadingWindows.Contains(id))
                {
                    return;
                }
                UIBaseWindow baseWindow = await this.ShowBaseWindowAsync(id, showData);
                if (baseWindow != null)
                {
                    this.RealShowWindow(baseWindow, id, showData, preWindowID);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        public async ETTask ShowWindowAsync<T>(WindowID preWindowID = WindowID.WindowID_Invaild, ShowWindowData showData = null) where T : Entity
        {
            WindowID windowsId = this.GetWindowIdByGeneric<T>();
            await this.ShowWindowAsync(windowsId, preWindowID, showData);
        }

        public async ETTask HideAndShowWindowStackAsync(WindowID hideWindowId, WindowID showWindowId)
        {
            this.HideWindow(hideWindowId, true);
            await this.ShowWindowAsync(showWindowId, preWindowID: hideWindowId);
        }

        public async ETTask HideAndShowWindowStackAsync<T, K>() where T : Entity where K : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            WindowID showWindowId = this.GetWindowIdByGeneric<K>();
            await this.HideAndShowWindowStackAsync(hideWindowId, showWindowId);
        }

        public void HideWindow(WindowID id, bool isPushToStack = false)
        {
            if (!this.CheckDirectlyHide(id))
            {
                Log.Warning($"检测关闭 WindowsID: {id} 失败！");
                return;
            }

            if (isPushToStack)
            {
                return;
            }

            if (this.HideWindowsStack.Count <= 0)
            {
                return;
            }

            WindowID preWindowID = this.HideWindowsStack.Pop();
            this.ShowWindowAsync(preWindowID).NoContext();
        }

        public void HideWindow<T>(bool isPushToStack = false) where T : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            this.HideWindow(hideWindowId, isPushToStack);
        }

        public void UnLoadWindow(WindowID id, bool isDispose = true)
        {
            UIBaseWindow baseWindow = this.GetUIBaseWindow(id);
            if (baseWindow == null)
            {
                Log.Error($"UIBaseWindow WindowId {id} is null!!!");
                return;
            }
            UIEventComponent.Instance.GetUIEventHandler(id).BeforeUnload(baseWindow);
            if (baseWindow.IsPreLoad)
            {
                baseWindow.DestroyWindowNode();
            }
            if (isDispose)
            {
                this.AllWindowsDic.Remove((int)id);
                this.VisibleWindowsDic.Remove((int)id);
                this.VisibleWindowsQueue.Remove(id);
                baseWindow?.Dispose();
            }
        }

        public void UnLoadWindow<T>() where T : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            this.UnLoadWindow(hideWindowId);
        }

        private async ETTask<UIBaseWindow> ShowBaseWindowAsync(WindowID id, ShowWindowData showData = null)
        {
            UIBaseWindow baseWindow = this.GetUIBaseWindow(id);
            if (baseWindow == null)
            {
                if (UIPathComponent.Instance != null && UIPathComponent.Instance.WindowPrefabPath.ContainsKey((int)id))
                {
                    baseWindow = this.AddChild<UIBaseWindow>();
                    baseWindow.WindowID = id;
                    await this.LoadBaseWindowsAsync(baseWindow);
                }
            }
            else if (!baseWindow.IsPreLoad)
            {
                await this.LoadBaseWindowsAsync(baseWindow);
            }
            return baseWindow;
        }

        public void Destroy()
        {
            this.ClearAllWindow();
        }

        public UIBaseWindow GetWindow(WindowID id)
        {
            if (this.AllWindowsDic.TryGetValue((int)id, out UIBaseWindow window))
            {
                return window;
            }
            return null;
        }

        private UIBaseWindow GetUIBaseWindow(WindowID id)
        {
            if (this.AllWindowsDic.TryGetValue((int)id, out UIBaseWindow window))
            {
                return window;
            }
            return null;
        }

        public T GetDlgLogic<T>(bool isNeedShowState = false) where T : Entity
        {
            WindowID windowsId = this.GetWindowIdByGeneric<T>();
            UIBaseWindow baseWindow = this.GetUIBaseWindow(windowsId);
            if (baseWindow == null)
            {
                Log.Warning($"{windowsId} is not created!");
                return null;
            }
            if (!baseWindow.IsPreLoad)
            {
                Log.Warning($"{windowsId} is not loaded!");
                return null;
            }
            if (isNeedShowState && !this.IsWindowVisible(windowsId))
            {
                Log.Warning($"{windowsId} is need show state!");
                return null;
            }
            return baseWindow.GetComponent<T>();
        }

        public WindowID GetWindowIdByGeneric<T>() where T : Entity
        {
            if (UIPathComponent.Instance != null && UIPathComponent.Instance.WindowTypeIdDict.TryGetValue(typeof (T).Name, out int windowsId))
            {
                return (WindowID)windowsId;
            }
            Log.Error($"{typeof (T).FullName} is not have any windowId!");
            return WindowID.WindowID_Invaild;
        }

        public void CloseWindow(WindowID windowId)
        {
            if (!this.VisibleWindowsDic.ContainsKey((int)windowId))
            {
                return;
            }
            this.HideWindow(windowId);
            this.UnLoadWindow(windowId);
        }

        public void CloseWindow<T>() where T : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            this.CloseWindow(hideWindowId);
        }

        public void ClearAllWindow()
        {
            if (this.AllWindowsDic == null)
            {
                return;
            }
            this.HideWindowsStack.Clear();
            foreach (KeyValuePair<int, UIBaseWindow> window in this.AllWindowsDic)
            {
                UIBaseWindow baseWindow = window.Value;
                if (baseWindow == null || baseWindow.IsDisposed)
                {
                    continue;
                }
                if (this.VisibleWindowsDic.ContainsKey((int)baseWindow.WindowID))
                {
                    this.HideWindow(baseWindow.WindowID);
                }
                this.UnLoadWindow(baseWindow.WindowID, false);
                baseWindow?.Dispose();
            }
            this.AllWindowsDic.Clear();
            this.VisibleWindowsDic.Clear();
            this.LoadingWindows.Clear();
            this.VisibleWindowsQueue.Clear();
            this.HideWindowsStack.Clear();
            this.UIBaseWindowlistCached.Clear();
        }

        public void HideAllShownWindow(bool includeFixed = false)
        {
            this.UIBaseWindowlistCached.Clear();
            foreach (KeyValuePair<int, UIBaseWindow> window in this.VisibleWindowsDic)
            {
                if (window.Value.WindowData.windowType == UIWindowType.Fixed && !includeFixed)
                {
                    continue;
                }
                if (window.Value.IsDisposed)
                {
                    continue;
                }
                this.UIBaseWindowlistCached.Add((WindowID)window.Key);
                if (window.Value.IsPreLoad)
                {
                    window.Value.Root.Visible = false;
                }
                UIEventComponent.Instance.GetUIEventHandler(window.Value.WindowID).OnHideWindow(window.Value);
            }
            if (this.UIBaseWindowlistCached.Count > 0)
            {
                for (int i = 0; i < this.UIBaseWindowlistCached.Count; i++)
                {
                    this.VisibleWindowsDic.Remove((int)this.UIBaseWindowlistCached[i]);
                }
            }
            this.VisibleWindowsQueue.Clear();
            this.HideWindowsStack.Clear();
        }

        private void RealShowWindow(UIBaseWindow baseWindow, WindowID id, ShowWindowData showData = null, WindowID preWindowID = WindowID.WindowID_Invaild)
        {
            if (baseWindow == null || !baseWindow.IsPreLoad)
            {
                return;
            }
            if (baseWindow.WindowData.windowType == UIWindowType.PopUp && baseWindow.WindowID != WindowID.WindowID_MessageBox)
            {
                this.VisibleWindowsQueue.Add(id);
            }

            Entity contextData = showData == null ? null : showData.contextData;
            baseWindow.Root.Visible = true;
            baseWindow.Root.MoveToFront();
            UIEventComponent.Instance.GetUIEventHandler(id).OnShowWindow(baseWindow, contextData);

            this.VisibleWindowsDic[(int)id] = baseWindow;
            if (preWindowID != WindowID.WindowID_Invaild)
            {
                this.HideWindowsStack.Push(preWindowID);
            }
        }

        private bool CheckDirectlyHide(WindowID id)
        {
            if (!this.VisibleWindowsDic.ContainsKey((int)id))
            {
                return false;
            }
            UIBaseWindow baseWindow = this.VisibleWindowsDic[(int)id];
            if (baseWindow != null && !baseWindow.IsDisposed)
            {
                if (baseWindow.IsPreLoad)
                {
                    baseWindow.Root.Visible = false;
                }
                UIEventComponent.Instance.GetUIEventHandler(id).OnHideWindow(baseWindow);
            }
            this.VisibleWindowsDic.Remove((int)id);
            this.VisibleWindowsQueue.Remove(id);
            return true;
        }

        private async ETTask LoadBaseWindowsAsync(UIBaseWindow baseWindow)
        {
            string scenePath = UIPathComponent.GetScenePath(baseWindow.WindowID);
            if (string.IsNullOrEmpty(scenePath))
            {
                Log.Error($"{baseWindow.WindowID} is not Exist!");
                return;
            }

            this.LoadingWindows.Add(baseWindow.WindowID);
            try
            {
                PackedScene scene = await GodotAssetService.LoadAsync<PackedScene>(scenePath);
                if (scene == null)
                {
                    Log.Error($"UI scene load failed: {scenePath}");
                    return;
                }

                IAUIEventHandler handler = UIEventComponent.Instance.GetUIEventHandler(baseWindow.WindowID);
                handler.OnInitWindowCoreData(baseWindow);
                Control targetRoot = EUIRootHelper.GetTargetRoot(baseWindow.WindowData.windowType);
                if (targetRoot == null)
                {
                    Log.Error($"UI target root is null: {baseWindow.WindowID}");
                    return;
                }

                Control root = scene.Instantiate<Control>();
                if (root == null)
                {
                    Log.Error($"UI scene root is not Control: {scenePath}");
                    return;
                }
                root.Name = scenePath.GetFile().GetBaseName();
                root.Visible = false;
                targetRoot.AddChild(root);
                root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
                root.MoveToFront();

                baseWindow.SetRoot(root);
                handler.OnInitComponent(baseWindow);
                handler.OnRegisterUIEvent(baseWindow);
                this.AllWindowsDic[(int)baseWindow.WindowID] = baseWindow;
                Log.Info($"[GodotUI] loaded {baseWindow.WindowID} ({scenePath})");
            }
            catch (Exception e)
            {
                Log.Error($"UI scene load failed: {scenePath}\n{e}");
                this.AllWindowsDic.Remove((int)baseWindow.WindowID);
            }
            finally
            {
                this.LoadingWindows.Remove(baseWindow.WindowID);
            }
        }
    }
}
