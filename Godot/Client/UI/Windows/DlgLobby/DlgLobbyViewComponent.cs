using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgLobbyViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton EnterMapButton => this.root.Find<BaseButton>("E_EnterMap");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }
}
