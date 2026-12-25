using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgItemProp : Entity, IUILogic
    {
        public long itemId;
        public ItemContainerType ItemContainerType;

        public DlgItemPropViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgItemPropViewComponent>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgItemProp>(this.View.CloseMaskButton);
            this.View.AttrsList.Configure("res://Assets/UI/Items/Item_propAttr.tscn", minWidth: 380, minHeight: 32);
            this.View.AttrsList.AddItemRefreshListener(this.OnEntryLoopHandler);
            this.View.EquipButton.AddListenerAsync(this.OnEquipItemHandler);
            this.View.UnEquipButton.AddListenerAsync(this.OnUnEquipItemHandler);
            this.View.SellButton.AddListenerAsync(this.OnSellItemHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
        }

        public void OnEntryLoopHandler(Control item, int index)
        {
            Item itemEntity = ItemHelper.GetItem(this.Root(), this.itemId, this.ItemContainerType);
            if (itemEntity == null)
            {
                return;
            }
            EquipInfoComponent equipInfo = itemEntity.GetComponent<EquipInfoComponent>();
            if (equipInfo == null || index < 0 || index >= equipInfo.EntryList.Count)
            {
                return;
            }
            AttributeEntry entry = equipInfo.EntryList[index].Entity;
            PlayerNumericConfig config = PlayerNumericConfigCategory.Instance.Get(entry.Key);
            if (config == null)
            {
                return;
            }
            bool isPercent = config.isPercent > 0;
            string value = isPercent ? $"{(entry.Value * 0.0001f).ToString("0.00")}%" : entry.Value.ToString();
            item.Find<Label>("E_Des")?.SetText($"{config.Name}:{value}");
        }

        public async ETTask RefreshInfo(Item item, ItemContainerType type)
        {
            if (item == null)
            {
                return;
            }
            this.itemId = item.Id;
            this.ItemContainerType = type;

            this.View.Icon?.SetIcon(item.Config.Icon);
            this.View.NameText?.SetText(item.Config.Name);
            this.View.DesText?.SetText(item.Config.Desc);
            this.View.PriceText?.SetText($"售价: {item.Config.SellBasePrice}");
            this.View.ScoreText?.SetText("");

            bool isProp = item.Config.Type == (int)ItemType.Prop;
            this.View.EquipButton.SetVisible(!isProp && type == ItemContainerType.Bag);
            this.View.UnEquipButton.SetVisible(!isProp && type == ItemContainerType.Equip);
            this.View.SellButton.SetVisible(type == ItemContainerType.Bag);
            this.View.AttrsList.SetVisible(true, 0);

            EquipInfoComponent equipInfo = item.GetComponent<EquipInfoComponent>();
            int count = equipInfo?.EntryList.Count ?? 0;
            this.View.AttrsList.SetVisible(true, count);
            await ETTask.CompletedTask;
        }

        public async ETTask OnSellItemHandler()
        {
            try
            {
                int errorCode = await ItemApplyHelper.SellBagItem(this.Root(), this.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.CloseAndRefresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public async ETTask OnEquipItemHandler()
        {
            try
            {
                int errorCode = await ItemApplyHelper.EquipItem(this.Root(), this.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.CloseAndRefresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public async ETTask OnUnEquipItemHandler()
        {
            try
            {
                int errorCode = await ItemApplyHelper.UnEquipItem(this.Root(), this.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.CloseAndRefresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        private void CloseAndRefresh()
        {
            UIComponent ui = this.Root().GetComponent<UIComponent>();
            ui.HideWindow(WindowID.WindowID_ItemProp);
            DlgBag bag = ui.GetDlgLogic<DlgBag>(true);
            bag?.Refresh();
            DlgRoleInfo roleInfo = ui.GetDlgLogic<DlgRoleInfo>(true);
            if (roleInfo != null)
            {
                roleInfo.Refresh();
                roleInfo.RefreshEquipshowItems().NoContext();
            }
        }
    }
}
