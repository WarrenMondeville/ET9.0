using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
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

        private async ETTask OnSelectedHandler(EquipPosition pos)
        {
            Item item = this.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            if (item == null)
            {
                return;
            }
            UIComponent ui = this.Root().GetComponent<UIComponent>();
            await ui.ShowWindowAsync(WindowID.WindowID_ItemProp);
            DlgItemProp dlgItemProp = ui.GetDlgLogic<DlgItemProp>();
            if (dlgItemProp != null)
            {
                await dlgItemProp.RefreshInfo(item, ItemContainerType.Equip);
            }
        }

        public async ETTask RefreshShowItem(EquipPosition pos)
        {
            Item item = this.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            this.root?.Find<TextureRect>("E_Icon")?.SetIcon(item != null ? item.Config.Icon : null);
            this.root?.Find<BaseButton>("E_Quality")?.SetTooltipText(item != null ? item.Config.Name : "");
            await ETTask.CompletedTask;
        }

        public async ETTask RefreshShowItem(int configId)
        {
            ItemConfig config = ItemConfigCategory.Instance.Get(configId);
            this.root?.Find<TextureRect>("E_Icon")?.SetIcon(config != null ? config.Icon : null);
            this.root?.Find<BaseButton>("E_Quality")?.SetTooltipText(config != null ? config.Name : "");
            await ETTask.CompletedTask;
        }
    }
}
