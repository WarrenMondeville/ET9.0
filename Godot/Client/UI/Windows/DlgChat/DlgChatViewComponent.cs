using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgChatViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public Button SendButton => this.root.Find<Button>("E_Send");
        public LineEdit MsgInput => this.root.Find<LineEdit>("E_Msg");
        public UIList ChatList => this.root.Find<UIList>("E_Chat");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }
}
