using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgMainViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public Label LvText => this.root.Find<Label>("E_lv");
        public Label GoldText => this.root.Find<Label>("E_gold");
        public Label ExpText => this.root.Find<Label>("E_exp");
        public BaseButton RoleButton => this.root.Find<BaseButton>("E_role");
        public BaseButton ForgeButton => this.root.Find<BaseButton>("E_forge");
        public BaseButton AdventureButton => this.root.Find<BaseButton>("E_adventure");
        public BaseButton BagButton => this.root.Find<BaseButton>("E_bag");
        public BaseButton TaskButton => this.root.Find<BaseButton>("E_task");
        public BaseButton RankButton => this.root.Find<BaseButton>("E_rank");
        public BaseButton ChatButton => this.root.Find<BaseButton>("E_chat");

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
