using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgHelper : Entity, IUILogic
    {
        public DlgHelperViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgHelperViewComponent>();
        public void RegisterUIEvent() { }
        public void ShowWindow(Entity contextData = null) { }
    }
}
