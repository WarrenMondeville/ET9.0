using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgBagViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public BaseButton WeaponTab => this.root.Find<BaseButton>("E_Weapon");
        public BaseButton ArmorTab => this.root.Find<BaseButton>("E_Armor");
        public BaseButton RingTab => this.root.Find<BaseButton>("E_Ring");
        public BaseButton PropTab => this.root.Find<BaseButton>("E_Prop");
        public BaseButton PreviousButton => this.root.Find<BaseButton>("E_Previious");
        public BaseButton NextButton => this.root.Find<BaseButton>("E_Next");
        public Label PageText => this.root.Find<Label>("E_Page");
        public UIList List => this.root.Find<UIList>("E_BagItems");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
