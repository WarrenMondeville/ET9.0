using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [AUIEvent(WindowID.WindowID_Adventure)]
    public class DlgAdventureEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitNode(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddNode<DlgAdventureViewNode>(); uiBaseWindow.AddNode<DlgAdventure>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetNode<DlgAdventure>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetNode<DlgAdventure>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
