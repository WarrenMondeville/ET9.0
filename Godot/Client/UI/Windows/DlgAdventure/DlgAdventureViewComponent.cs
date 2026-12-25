using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgAdventureViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList LevelList => this.root.Find<UIList>("E_Level");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
