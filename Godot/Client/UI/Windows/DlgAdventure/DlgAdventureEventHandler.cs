using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    [AUIEvent(WindowID.WindowID_Adventure)]
    public class DlgAdventureEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgAdventureViewComponent>(); uiBaseWindow.AddComponent<DlgAdventure>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgAdventure>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgAdventure>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
