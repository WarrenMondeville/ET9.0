using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgHelperViewNode : Entity, IAwake, IDestroy
    {
        private Control root;
        public Label Tip => this.root.Find<Label>("E_Tip");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
