using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_Rank)]
    public class DlgRankEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgRankViewNode>(); uiBaseWindow.AddNode<DlgRank>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgRank>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgRank>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgRank>().OnHideWindow(); }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgRank>().OnHideWindow(); }
    }
}
