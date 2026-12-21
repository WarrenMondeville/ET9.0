using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof(DlgItemProp))]
    [FriendOf(typeof(ET.EquipInfoComponent))]
    [FriendOf(typeof(ET.AttributeEntry))]
    public static class DlgItemPropSystem
    {
        public static void RegisterUIEvent(this DlgItemProp self)
        {
            self.RegisterCloseEvent<DlgItemProp>(self.View.E_CloseMaskButton);
            self.View.E_AttrsLoopVerticalScrollRect.AddItemRefreshListener(self.OnEntryLoopHandler);
            self.View.E_EquipButton.AddListenerAsync(self.OnEquipItemHandler);
            self.View.E_UnEquipButton.AddListenerAsync(self.OnUnEquipItemHandler);
            self.View.E_SellButton.AddListenerAsync(self.OnSellItemHandler);
        }

        public static void ShowWindow(this DlgItemProp self, Entity contextData = null)
        {
        }

        public static void HideWindow(this DlgItemProp self)
        {
            self.RemoveUIScrollItems(self.ScrollItemAttrs); self.ScrollItemAttrs = null;
        }

        public static void OnEntryLoopHandler(this DlgItemProp self, Transform trans, int index)
        {
            Scroll_Item_propAttr scrollItemPropAttr = self.ScrollItemAttrs[index].BindTrans(trans);
            Item item = ItemHelper.GetItem(self.Root(), self.itemId, self.ItemContainerType);
            AttributeEntry entry = item.GetComponent<EquipInfoComponent>().EntryList[index].Entity;
            var name = PlayerNumericConfigCategory.Instance.Get(entry.Key).Name;
            var isPercent = PlayerNumericConfigCategory.Instance.Get(entry.Key).isPercent>0;
            var value = isPercent? $"{(entry.Value * 0.0001f).ToString("0.00")}%" : entry.Value.ToString();
            scrollItemPropAttr.E_DesText.text = $"{name}:{value}";
        }

        public static async ETTask OnSellItemHandler(this DlgItemProp self)
        {
            try
            {
                int errorCode = await ItemApplyHelper.SellBagItem(self.Root(), self.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
                //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        public static async ETTask OnEquipItemHandler(this DlgItemProp self)
        {
            try
            {
                int errorCode = await ItemApplyHelper.EquipItem(self.Root(), self.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
                //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        public static async ETTask OnUnEquipItemHandler(this DlgItemProp self)
        {
            try
            {
                int errorCode = await ItemApplyHelper.UnEquipItem(self.Root(), self.itemId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
                //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgRoleInfo>().RefreshEquipshowItems();
               // self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        public static async ETTask RefreshInfo(this DlgItemProp self, Item item, ItemContainerType type)
        {
            self.itemId = item.Id;
            self.ItemContainerType = type;

            var sprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
            if (self.IsDisposed || self.itemId != item.Id)
            {
                return;
            }
            self.View.E_IconImage.overrideSprite = sprite;
            self.View.E_QualityImage.color = item.ItemQulityColor();
            self.View.E_NameText.text = item.Config.Name;
            self.View.E_DesText.text = item.Config.Desc;
            self.View.E_PriceText.text = item.Config.SellBasePrice.ToString();

            if (item.Config.Type == (int)ItemType.Prop)
            {
                self.View.E_EquipButton.SetVisible(false);
                self.View.E_UnEquipButton.SetVisible(false);
                self.View.E_SellButton.SetVisible(false);
                self.View.E_AttrsLoopVerticalScrollRect.SetVisible(true, 0);
                self.View.E_SellButton.SetVisible(type == ItemContainerType.Bag);
            }
            else
            {
                self.View.E_EquipButton.SetVisible(type == ItemContainerType.Bag);
                self.View.E_UnEquipButton.SetVisible(type == ItemContainerType.Equip);
                self.View.E_SellButton.SetVisible(type == ItemContainerType.Bag);
            }

            int count = item.GetComponent<EquipInfoComponent>().EntryList.Count;
            self.ScrollItemAttrs = self.AddUIScrollItems(self.ScrollItemAttrs, count);
            self.View.E_AttrsLoopVerticalScrollRect.SetVisible(true,count);
        }
    }
}
