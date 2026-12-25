using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgServerViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public UIList List => this.root.Find<UIList>("ELoopScrollList_server");
        public BaseButton EnterGameButton => this.root.Find<BaseButton>("E_EnterGame");
        public Label Status => this.root.Find<Label>("E_Status");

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
