using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgRoleInfoViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public Label PowerText => this.root.Find<Label>("E_power");
        public Label AttributePointText => this.root.Find<Label>("E_attributePoint");
        public BaseButton UpLevelButton => this.root.Find<BaseButton>("E_UpLevel");
        public Control AttributeItem0 => this.root.Find<Control>("ES_AttributeItem");
        public Control AttributeItem1 => this.root.Find<Control>("ES_AttributeItem1");
        public Control AttributeItem2 => this.root.Find<Control>("ES_AttributeItem2");
        public Control AttributeItem3 => this.root.Find<Control>("ES_AttributeItem3");
        public Control EquipItemHead => this.root.Find<Control>("ES_EquipItem_Head");
        public Control EquipItemClothes => this.root.Find<Control>("ES_EquipItem_Clothes");
        public Control EquipItemShoes => this.root.Find<Control>("ES_EquipItem_Shoes");
        public Control EquipItemRing => this.root.Find<Control>("ES_EquipItem_Ring");
        public Control EquipItemWeapon => this.root.Find<Control>("ES_EquipItem_Weapon");
        public Control EquipItemShield => this.root.Find<Control>("ES_EquipItem_Shield");
        public UIList AttrsList => this.root.Find<UIList>("E_attrs");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
