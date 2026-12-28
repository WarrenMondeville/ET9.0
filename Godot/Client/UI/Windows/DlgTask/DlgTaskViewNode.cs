using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgTaskViewNode : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList TaskList => this.root.Find<UIList>("E_Tasks");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
