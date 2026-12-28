using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgHelper : Entity, IUILogic
    {
        public DlgHelperViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgHelperViewNode>();
        public void RegisterUIEvent() { }
        public void ShowWindow(Entity contextData = null) { }
    }
}
