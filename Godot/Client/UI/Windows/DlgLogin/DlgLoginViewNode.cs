using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgLoginViewNode : Entity, IAwake, IDestroy
    {
        private Control root;
        public LineEdit AccountInput => this.root.Find<LineEdit>("E_Account");
        public LineEdit PasswordInput => this.root.Find<LineEdit>("E_Password");
        public BaseButton LoginButton => this.root.Find<BaseButton>("E_Login");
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
