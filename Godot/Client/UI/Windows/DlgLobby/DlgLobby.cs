using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgLobby : Entity, IUILogic
    {
        public DlgLobbyViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgLobbyViewNode>();

        public void RegisterUIEvent()
        {
            this.View.EnterMapButton.AddListener(() => this.OnEnterMapClickHandler().Forget());
        }

        public void ShowWindow(Entity contextData = null)
        {
        }

        public async UniTask OnEnterMapClickHandler()
        {
            await EnterMapHelper.EnterMapAsync(this.Root());
        }
    }
}
