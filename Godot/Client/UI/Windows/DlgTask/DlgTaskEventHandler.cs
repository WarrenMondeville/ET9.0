using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_Task)]
    public class DlgTaskEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgTaskViewNode>(); uiBaseWindow.AddNode<DlgTask>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgTask>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgTask>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
