using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgForgeViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList ProductionList => this.root.Find<UIList>("E_Production");
        public Label Mat1Text => this.root.Find<Label>("E_Mat1");
        public Label Mat2Text => this.root.Find<Label>("E_Mat2");
        public Control Queue1Control => this.root.Find<Control>("ES_MakeQueue1");
        public Control Queue2Control => this.root.Find<Control>("ES_MakeQueue2");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
