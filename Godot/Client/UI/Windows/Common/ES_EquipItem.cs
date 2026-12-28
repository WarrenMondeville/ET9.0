using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class ES_EquipItem : Entity, IAwake<Control>, IDestroy
    {
        private Control root;

        public void Awake(Control control)
        {
            this.root = control;
        }

        public void Destroy()
        {
            this.root = null;
        }

        public void RegisterEventHandler(EquipPosition pos)
        {
            this.root?.Find<BaseButton>("E_Quality")?.AddListenerAsync(() => this.OnSelectedHandler(pos));
        }

        private async UniTask OnSelectedHandler(EquipPosition pos)
        {
            Item item = this.Root().GetNode<EquipmentsNode>().GetEquipItemByPosition(pos);
            if (item == null)
            {
                return;
            }
            UINode ui = this.Root().GetNode<UINode>();
            await ui.ShowWindowAsync(WindowID.WindowID_ItemProp);
            DlgItemProp dlgItemProp = ui.GetDlgLogic<DlgItemProp>();
            if (dlgItemProp != null)
            {
                await dlgItemProp.RefreshInfo(item, ItemContainerType.Equip);
            }
        }

        public async UniTask RefreshShowItem(EquipPosition pos)
        {
            Item item = this.Root().GetNode<EquipmentsNode>().GetEquipItemByPosition(pos);
            this.root?.Find<TextureRect>("E_Icon")?.SetIcon(item != null ? item.Config.Icon : null);
            this.root?.Find<BaseButton>("E_Quality")?.SetTooltipText(item != null ? item.Config.Name : "");
            await UniTask.CompletedTask;
        }

        public async UniTask RefreshShowItem(int configId)
        {
            ItemConfig config = ItemConfigCategory.Instance.Get(configId);
            this.root?.Find<TextureRect>("E_Icon")?.SetIcon(config != null ? config.Icon : null);
            this.root?.Find<BaseButton>("E_Quality")?.SetTooltipText(config != null ? config.Name : "");
            await UniTask.CompletedTask;
        }
    }
}
