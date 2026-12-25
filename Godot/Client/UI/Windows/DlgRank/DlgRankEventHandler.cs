using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    [AUIEvent(WindowID.WindowID_Rank)]
    public class DlgRankEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgRankViewComponent>(); uiBaseWindow.AddComponent<DlgRank>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgRank>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().OnHideWindow(); }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().OnHideWindow(); }
    }
}
