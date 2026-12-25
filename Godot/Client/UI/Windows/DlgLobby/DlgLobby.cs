using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgLobby : Entity, IUILogic
    {
        public DlgLobbyViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgLobbyViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.EnterMapButton.AddListener(() => this.OnEnterMapClickHandler().NoContext());
        }

        public void ShowWindow(Entity contextData = null)
        {
        }

        public async ETTask OnEnterMapClickHandler()
        {
            await EnterMapHelper.EnterMapAsync(this.Root());
        }
    }
}
