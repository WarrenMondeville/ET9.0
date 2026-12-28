using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgRankViewNode : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList RankList => this.root.Find<UIList>("E_Rank");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
