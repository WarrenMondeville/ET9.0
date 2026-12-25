using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    [AUIEvent(WindowID.WindowID_Bag)]
    public class DlgBagEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgBagViewComponent>(); uiBaseWindow.AddComponent<DlgBag>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgBag>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgBag>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgBag>().HideWindow(); }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
