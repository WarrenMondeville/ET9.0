using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_Login)]
    public class DlgLoginEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgLoginViewNode>(); uiBaseWindow.AddNode<DlgLogin>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgLogin>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgLogin>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
