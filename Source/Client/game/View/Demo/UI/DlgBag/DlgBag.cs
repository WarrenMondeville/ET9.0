using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(BagComponent))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgBag :Entity,IAwake,IUILogic
	{

		public DlgBagViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgBagViewComponent>();}

		public Dictionary<int, Scroll_Item_bagItem> ScrollItemBagItems { get; set; } = new();

		public ItemType CurrentItemType;

		public int CurrentPageIndex = 0;

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgBag>(this.View.E_closeButton);
		    this.View.E_TopButtonToggleGroup.AddListener(this.OnTopToggleSelectHandler);
		    this.View.E_NextButton.AddListener(this.OnNextPageHandler);
		    this.View.E_PreviiousButton.AddListener(this.OnPreviousPageHandler);

		    this.View.E_BagItemsLoopVerticalScrollRect.AddItemRefreshListener(this.OnLoopItemRefreshHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.View.E_WeaponToggle.IsSelected(true);
		}

		public void HideWindow()
		{
		    this.RemoveUIScrollItems(this.ScrollItemBagItems); this.ScrollItemBagItems = null;
		}

		public void Refresh()
		{
		    this.RefreshItems();
		    this.RefreshPageIndexInfo();
		}

		public void RefreshItems()
		{
		    List<Item> items = this.Root().GetComponent<BagComponent>().GetItemsByType(this.CurrentItemType);
		    int showCount = items == null? 0 : items.Count - (this.CurrentPageIndex * 30);
		    showCount = showCount > 30? 30 : showCount;
		    this.ScrollItemBagItems = this.AddUIScrollItems(this.ScrollItemBagItems, showCount);
		    this.View.E_BagItemsLoopVerticalScrollRect.SetVisible(true, showCount);
		}

		public void RefreshPageIndexInfo()
		{
		    int itemCount = this.Root().GetComponent<BagComponent>().GetItemCountByType(this.CurrentItemType);
		    int maxShowCount = this.CurrentPageIndex * 30 + 30;
		    this.View.E_PreviiousButton.interactable = this.CurrentPageIndex != 0;
		    this.View.E_NextButton.interactable = itemCount > maxShowCount;

		    int maxPageIndex = Mathf.CeilToInt(itemCount / 30.0f);
		    this.View.E_PageText.text = $"{this.CurrentPageIndex + 1} / {maxPageIndex}";
		}

		public void OnLoopItemRefreshHandler(Transform trans, int index)
		{
		    List<Item> itemList = this.Root().GetComponent<BagComponent>().GetItemsByType(this.CurrentItemType);
		    Scroll_Item_bagItem scrollItemBagItem = this.ScrollItemBagItems[index].BindTrans(trans);
		    index = this.CurrentPageIndex * 30 + index;
		    scrollItemBagItem.Refresh(itemList[index].Id).NoContext();
		}

		public void OnTopToggleSelectHandler(int index)
		{
		    this.CurrentItemType = (ItemType) index;
		    this.CurrentPageIndex = 0;
		    this.Refresh();
		}

		public void OnNextPageHandler()
		{
		    this.CurrentPageIndex++;
		    this.Refresh();
		}

		public void OnPreviousPageHandler()
		{
		    this.CurrentPageIndex--;
		    this.Refresh();
		}
	}
}
