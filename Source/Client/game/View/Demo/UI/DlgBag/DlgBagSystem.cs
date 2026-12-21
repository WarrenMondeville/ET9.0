using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof (DlgBag))]
    [FriendOf(typeof (BagComponent))]
    public static class DlgBagSystem
    {
        public static void RegisterUIEvent(this DlgBag self)
        {
            self.RegisterCloseEvent<DlgBag>(self.View.E_closeButton);
            self.View.E_TopButtonToggleGroup.AddListener(self.OnTopToggleSelectHandler);
            self.View.E_NextButton.AddListener(self.OnNextPageHandler);
            self.View.E_PreviiousButton.AddListener(self.OnPreviousPageHandler);

            self.View.E_BagItemsLoopVerticalScrollRect.AddItemRefreshListener(self.OnLoopItemRefreshHandler);
        }

        public static void ShowWindow(this DlgBag self, Entity contextData = null)
        {
            self.View.E_WeaponToggle.IsSelected(true);
        }

        public static void HideWindow(this DlgBag self)
        {
            self.RemoveUIScrollItems(self.ScrollItemBagItems); self.ScrollItemBagItems = null;
        }

        public static void Refresh(this DlgBag self)
        {
            self.RefreshItems();
            self.RefreshPageIndexInfo();
        }

        public static void RefreshItems(this DlgBag self)
        {
            List<Item> items = self.Root().GetComponent<BagComponent>().GetItemsByType(self.CurrentItemType);
            int showCount = items == null? 0 : items.Count - (self.CurrentPageIndex * 30);
            showCount = showCount > 30? 30 : showCount;
            self.ScrollItemBagItems = self.AddUIScrollItems(self.ScrollItemBagItems, showCount);
            self.View.E_BagItemsLoopVerticalScrollRect.SetVisible(true, showCount);
        }

        public static void RefreshPageIndexInfo(this DlgBag self)
        {
            int itemCount = self.Root().GetComponent<BagComponent>().GetItemCountByType(self.CurrentItemType);
            int maxShowCount = self.CurrentPageIndex * 30 + 30;
            self.View.E_PreviiousButton.interactable = self.CurrentPageIndex != 0;
            self.View.E_NextButton.interactable = itemCount > maxShowCount;

            int maxPageIndex = Mathf.CeilToInt(itemCount / 30.0f);
            self.View.E_PageText.text = $"{self.CurrentPageIndex + 1} / {maxPageIndex}";
        }

        public static void OnLoopItemRefreshHandler(this DlgBag self, Transform trans, int index)
        {
            List<Item> itemList = self.Root().GetComponent<BagComponent>().GetItemsByType(self.CurrentItemType);
            Scroll_Item_bagItem scrollItemBagItem = self.ScrollItemBagItems[index].BindTrans(trans);
            index = self.CurrentPageIndex * 30 + index;
            scrollItemBagItem.Refresh(itemList[index].Id).NoContext();
        }

        public static void OnTopToggleSelectHandler(this DlgBag self, int index)
        {
            self.CurrentItemType = (ItemType) index;
            self.CurrentPageIndex = 0;
            self.Refresh();
        }
        public static void OnNextPageHandler(this DlgBag self)
        {
            self.CurrentPageIndex++;
            self.Refresh();
        }
        public static void OnPreviousPageHandler(this DlgBag self)
        {
            self.CurrentPageIndex--;
            self.Refresh();
        }
    }
}
