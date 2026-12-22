using System.Collections.Generic;
using YooAsset;
using System;
using UnityEngine;

namespace ET.Client
{
    public interface IUILogic
    {
        
    }

    public interface IUIScrollItem
    {
        
    }
    
    //[ChildType(typeof(UIBaseWindow))]
    [EnableMethod]
    [FriendOf(typeof(ShowWindowData))]
    [FriendOf(typeof(UIBaseWindow))]
    [FriendOf(typeof(UIPathComponent))]
    [FriendOf(typeof(WindowCoreData))]
    [ComponentOf(typeof(Scene))]
    public partial class UIComponent : Entity,IAwake,IDestroy
    {
        public HashSet<WindowID> LoadingWindows                = new HashSet<WindowID>();
        public List<WindowID> VisibleWindowsQueue              = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> AllWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public List<WindowID> UIBaseWindowlistCached           = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> VisibleWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public Stack<WindowID> HideWindowsStack                = new Stack<WindowID>();
        public readonly Dictionary<string, HandleBase> AssetHandles = new Dictionary<string, HandleBase>();

        public void Awake()
        {
            if (null != this.AllWindowsDic)
            {
                this.AllWindowsDic.Clear();
            }
            if (null != this.VisibleWindowsDic)
            {
                this.VisibleWindowsDic.Clear();
            }
            if (this.VisibleWindowsQueue != null)
            {
                this.VisibleWindowsQueue.Clear();
            }
            if (this.HideWindowsStack != null)
            {
                this.HideWindowsStack.Clear();
            }
        }

        /// <summary>
        /// 窗口是否是正在显示的
        /// </summary>
        /// <OtherParam name="id"></OtherParam>
        /// <returns></returns>
        public bool IsWindowVisible(WindowID id)
        {
            return this.VisibleWindowsDic.ContainsKey((int)id);
        }

        /// <summary>
        /// 隐藏最新出现的窗口
        /// </summary>
        public void HideLastWindows()
        {
            if (this.VisibleWindowsQueue.Count <= 0)
            {
                return;
            }
            WindowID windowID  = this.VisibleWindowsQueue[this.VisibleWindowsQueue.Count - 1];
            if (!this.IsWindowVisible(windowID))
            {
               return;
            }
            this.HideWindow(windowID);
        }

        /// <summary>
        /// 彻底关闭最新出现的窗口
        /// </summary>
        public void CloseLastWindows()
        {
            if (this.VisibleWindowsQueue.Count <= 0)
            {
                return;
            }
            WindowID windowID  = this.VisibleWindowsQueue[this.VisibleWindowsQueue.Count - 1];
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
                if (null != baseWindow)
                {
                    this.RealShowWindow(baseWindow, id, showData,preWindowID);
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
           await this.ShowWindowAsync(windowsId,preWindowID,showData);
        }

        public async ETTask HideAndShowWindowStackAsync(WindowID hideWindowId, WindowID showWindowId)
        {
            this.HideWindow(hideWindowId,true);
            await this.ShowWindowAsync(showWindowId,preWindowID:hideWindowId);
        }

        public async ETTask HideAndShowWindowStackAsync<T,K>() where T : Entity  where K : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            WindowID showWindowId = this.GetWindowIdByGeneric<K>();
            await this.HideAndShowWindowStackAsync(hideWindowId,showWindowId);
        }

        /// <summary>
        /// 隐藏ID指定的UI窗口
        /// </summary>
        /// <OtherParam name="id"></OtherParam>
        /// <OtherParam name="onComplete"></OtherParam>
        public void HideWindow(WindowID id, bool isPushToStack = false)
        {
            if ( !this.CheckDirectlyHide(id))
            {
                Log.Warning($"检测关闭 WindowsID: {id} 失败！");
                return;
            }

            if ( isPushToStack )
            {
                return;
            }

            if (this.HideWindowsStack.Count <= 0)
            {
                return;
            }

            WindowID preWindowID = this.HideWindowsStack.Pop(); ;
            this.ShowWindowAsync(preWindowID).NoContext();
        }

        public void HideWindow<T>(bool isPushToStack = false) where T : Entity
        {
            WindowID hideWindowId = this.GetWindowIdByGeneric<T>();
            this.HideWindow(hideWindowId,isPushToStack);
        }

        /// <summary>
        /// 卸载指定的UI窗口实例
        /// </summary>
        /// <OtherParam name="id"></OtherParam>
        public void UnLoadWindow(WindowID id, bool isDispose = true)
        {
            UIBaseWindow baseWindow = this.GetUIBaseWindow(id);
            if (null == baseWindow)
            {
              Log.Error($"UIBaseWindow WindowId {id} is null!!!");
              return;
            }
            UIEventComponent.Instance.GetUIEventHandler(id).BeforeUnload(baseWindow);
            if(baseWindow.IsPreLoad)
            {
                UnityEngine.Object.Destroy( baseWindow.UIPrefabGameObject);
                baseWindow.UIPrefabGameObject = null;
            }
            if (isDispose)
            {
                this.AllWindowsDic.Remove((int) id);
                this.VisibleWindowsDic.Remove((int) id);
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
            if (null == baseWindow)
            {
                if (UIPathComponent.Instance.WindowPrefabPath.ContainsKey((int)id))
                {
                    baseWindow          = this.AddChild<UIBaseWindow>();
                    baseWindow.WindowID = id;
                    await this.LoadBaseWindowsAsync(baseWindow);
                }
            }
            if (!baseWindow.IsPreLoad)
            {
                await this.LoadBaseWindowsAsync(baseWindow);
            }
            return baseWindow;
        }

        public void Destroy()
        {
            this.ClearAllWindow();
            foreach (HandleBase handle in this.AssetHandles.Values)
            {
                handle.Release();
            }
            this.AssetHandles.Clear();
        }

        private UIBaseWindow GetUIBaseWindow(WindowID id)
        {
            if (this.AllWindowsDic.ContainsKey((int)id))
            {
                return this.AllWindowsDic[(int)id];
            }
            return null;
        }

        public T GetDlgLogic<T>(bool isNeedShowState = false) where  T : Entity
        {
            WindowID windowsId = this.GetWindowIdByGeneric<T>();
            UIBaseWindow baseWindow = this.GetUIBaseWindow(windowsId);
            if ( null == baseWindow )
            {
                Log.Warning($"{windowsId} is not created!");
                return null;
            }
            if ( !baseWindow.IsPreLoad )
            {
                Log.Warning($"{windowsId} is not loaded!");
                return null;
            }

            if (isNeedShowState )
            {
                if ( !this.IsWindowVisible(windowsId) )
                {
                    Log.Warning($"{windowsId} is need show state!");
                    return null;
                }
            }

            return baseWindow.GetComponent<T>();
        }

        public WindowID GetWindowIdByGeneric<T>() where  T : Entity
        {
            if ( UIPathComponent.Instance.WindowTypeIdDict.TryGetValue(typeof(T).Name,out int windowsId) )
            {
                return (WindowID)windowsId;
            }
            Log.Error($"{typeof(T).FullName} is not have any windowId!" );
            return  WindowID.WindowID_Invaild;
        }

        public void CloseWindow(WindowID windowId)
        {
            if (!this.VisibleWindowsDic.ContainsKey((int)windowId))
            {
                return;
            }
            this.HideWindow(windowId);
            this.UnLoadWindow(windowId);
            Debug.Log("<color=magenta>## close window without PopNavigationWindow() ##</color>");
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
            // 清空所有窗口时不再恢复栈内上一个窗口，避免后台异步重新打开已销毁的窗口
            this.HideWindowsStack.Clear();
            foreach (KeyValuePair<int, UIBaseWindow> window in this.AllWindowsDic)
            {
                UIBaseWindow baseWindow = window.Value;
                if (baseWindow == null|| baseWindow.IsDisposed)
                {
                    continue;
                }
                this.HideWindow(baseWindow.WindowID);
                this.UnLoadWindow(baseWindow.WindowID,false);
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
                    continue;
                if (window.Value.IsDisposed)
                {
                    continue;
                }

                this.UIBaseWindowlistCached.Add((WindowID)window.Key);
                window.Value.UIPrefabGameObject?.SetActive(false);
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
            if (baseWindow.WindowData.windowType == UIWindowType.PopUp && baseWindow.WindowID != WindowID.WindowID_MessageBox)
            {
                this.VisibleWindowsQueue.Add(id);
            }

            Entity contextData = showData == null ? null : showData.contextData;
            baseWindow.UIPrefabGameObject?.SetActive(true);
            UIEventComponent.Instance.GetUIEventHandler(id).OnShowWindow(baseWindow,contextData);

            this.VisibleWindowsDic[(int)id] = baseWindow;
            if (preWindowID != WindowID.WindowID_Invaild)
            {
                this.HideWindowsStack.Push(preWindowID);
            }

            Debug.Log("<color=magenta>### current Navigation window </color>" + baseWindow.WindowID.ToString());
        }

        private bool CheckDirectlyHide(WindowID id)
        {
            if (!this.VisibleWindowsDic.ContainsKey((int)id))
            {
                return false;
            }

            UIBaseWindow baseWindow = this.VisibleWindowsDic[(int)id];
            if (baseWindow != null && !baseWindow.IsDisposed )
            {
                baseWindow.UIPrefabGameObject?.SetActive(false);
                UIEventComponent.Instance.GetUIEventHandler(id).OnHideWindow(baseWindow);
            }
            this.VisibleWindowsDic.Remove((int)id);
            this.VisibleWindowsQueue.Remove(id);
            return true;
        }

        /// <summary>
        /// 异步加载
        /// </summary>
        private async ETTask LoadBaseWindowsAsync(UIBaseWindow baseWindow)
        {

            if ( !UIPathComponent.Instance.WindowPrefabPath.TryGetValue((int)baseWindow.WindowID,out string value) )
            {
                Log.Error($"{baseWindow.WindowID} is not Exist!");
                return;
            }
            this.LoadingWindows.Add(baseWindow.WindowID);
            string location = $"Assets/Res/game/Bundles/UI/Dlg/{value}.prefab";
            if (!this.AssetHandles.TryGetValue(location, out HandleBase handle))
            {
                handle = YooAssets.LoadAssetAsync<GameObject>(location);
                await handle.Task;
                this.AssetHandles[location] = handle;
            }
            GameObject go = (handle as AssetHandle)?.AssetObject as GameObject;
            if (go == null)
            {
                Log.Error($"UI prefab load failed: {location}");
                this.LoadingWindows.Remove(baseWindow.WindowID);
                return;
            }
            baseWindow.UIPrefabGameObject      = UnityEngine.Object.Instantiate(go);
            baseWindow.UIPrefabGameObject.name = go.name;

            UIEventComponent.Instance.GetUIEventHandler(baseWindow.WindowID).OnInitWindowCoreData(baseWindow);

            baseWindow?.SetRoot(EUIRootHelper.GetTargetRoot(baseWindow.WindowData.windowType));
            baseWindow.uiTransform.SetAsLastSibling();

            UIEventComponent.Instance.GetUIEventHandler(baseWindow.WindowID).OnInitComponent(baseWindow);
            UIEventComponent.Instance.GetUIEventHandler(baseWindow.WindowID).OnRegisterUIEvent(baseWindow);

            this.AllWindowsDic[(int)baseWindow.WindowID] = baseWindow;
            this.LoadingWindows.Remove(baseWindow.WindowID);
        }

        public class UIComponent_AwakeSystem: AwakeSystem<UIComponent>
        {
            protected override void Awake(UIComponent self)
            {
                self.Awake();
            }
        }

        public class UIComponent_DestroySystem: DestroySystem<UIComponent>
        {
            protected override void Destroy(UIComponent self)
            {
                self.Destroy();
            }
        }
    }
}
