using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgRolesViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public UIList RolesList => this.root.Find<UIList>("E_Roles");
        public LineEdit InputRoleName => this.root.Find<LineEdit>("E_InputRoleName");
        public BaseButton CreateRoleButton => this.root.Find<BaseButton>("E_CreateRole");
        public BaseButton DeletRoleButton => this.root.Find<BaseButton>("E_DeletRole");
        public BaseButton StartGameButton => this.root.Find<BaseButton>("E_StartGame");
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
