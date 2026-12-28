using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_ItemProp)]
    public class DlgItemPropEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgItemPropViewNode>(); uiBaseWindow.AddNode<DlgItemProp>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgItemProp>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgItemProp>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
