using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_RoleInfo)]
    public class DlgRoleInfoEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgRoleInfoViewNode>(); uiBaseWindow.AddNode<DlgRoleInfo>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgRoleInfo>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgRoleInfo>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgRoleInfo>().OnUnLoadWindow(); }
    }
}
