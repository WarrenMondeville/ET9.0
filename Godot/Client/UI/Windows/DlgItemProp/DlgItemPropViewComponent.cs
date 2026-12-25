using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgItemPropViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseMaskButton => this.root.Find<BaseButton>("E_CloseMask");
        public TextureRect Icon => this.root.Find<TextureRect>("E_Icon");
        public Label NameText => this.root.Find<Label>("E_Name");
        public Label DesText => this.root.Find<Label>("E_Des");
        public Label PriceText => this.root.Find<Label>("E_Price");
        public Label ScoreText => this.root.Find<Label>("E_Score");
        public BaseButton EquipButton => this.root.Find<BaseButton>("E_Equip");
        public BaseButton UnEquipButton => this.root.Find<BaseButton>("E_UnEquip");
        public BaseButton SellButton => this.root.Find<BaseButton>("E_Sell");
        public UIList AttrsList => this.root.Find<UIList>("E_Attrs");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
