using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(AttributeEntry))]
	[FriendOf(typeof(EquipInfoComponent))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgItemProp :Entity,IAwake,IUILogic
	{
		public long itemId;

		public DlgItemPropViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgItemPropViewComponent>();}
		public ItemContainerType ItemContainerType;

		public Dictionary<int, Scroll_Item_propAttr> ScrollItemAttrs { get; set; } = new();

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgItemProp>(this.View.E_CloseMaskButton);
		    this.View.E_AttrsLoopVerticalScrollRect.AddItemRefreshListener(this.OnEntryLoopHandler);
		    this.View.E_EquipButton.AddListenerAsync(this.OnEquipItemHandler);
		    this.View.E_UnEquipButton.AddListenerAsync(this.OnUnEquipItemHandler);
		    this.View.E_SellButton.AddListenerAsync(this.OnSellItemHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		}

		public void HideWindow()
		{
		    this.RemoveUIScrollItems(this.ScrollItemAttrs); this.ScrollItemAttrs = null;
		}

		public void OnEntryLoopHandler(Transform trans, int index)
		{
		    Scroll_Item_propAttr scrollItemPropAttr = this.ScrollItemAttrs[index].BindTrans(trans);
		    Item item = ItemHelper.GetItem(this.Root(), this.itemId, this.ItemContainerType);
		    AttributeEntry entry = item.GetComponent<EquipInfoComponent>().EntryList[index].Entity;
		    var name = PlayerNumericConfigCategory.Instance.Get(entry.Key).Name;
		    var isPercent = PlayerNumericConfigCategory.Instance.Get(entry.Key).isPercent>0;
		    var value = isPercent? $"{(entry.Value * 0.0001f).ToString("0.00")}%" : entry.Value.ToString();
		    scrollItemPropAttr.E_DesText.text = $"{name}:{value}";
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

		        this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
		        //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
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

		        this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
		        //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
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

		        this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_ItemProp);
		        //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgRoleInfo>().RefreshEquipshowItems();
		       // self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgBag>().Refresh();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }
		}

		public async ETTask RefreshInfo(Item item, ItemContainerType type)
		{
		    this.itemId = item.Id;
		    this.ItemContainerType = type;

		    var sprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
		    if (this.IsDisposed || this.itemId != item.Id)
		    {
		        return;
		    }
		    this.View.E_IconImage.overrideSprite = sprite;
		    this.View.E_QualityImage.color = item.ItemQulityColor();
		    this.View.E_NameText.text = item.Config.Name;
		    this.View.E_DesText.text = item.Config.Desc;
		    this.View.E_PriceText.text = item.Config.SellBasePrice.ToString();

		    if (item.Config.Type == (int)ItemType.Prop)
		    {
		        this.View.E_EquipButton.SetVisible(false);
		        this.View.E_UnEquipButton.SetVisible(false);
		        this.View.E_SellButton.SetVisible(false);
		        this.View.E_AttrsLoopVerticalScrollRect.SetVisible(true, 0);
		        this.View.E_SellButton.SetVisible(type == ItemContainerType.Bag);
		    }
		    else
		    {
		        this.View.E_EquipButton.SetVisible(type == ItemContainerType.Bag);
		        this.View.E_UnEquipButton.SetVisible(type == ItemContainerType.Equip);
		        this.View.E_SellButton.SetVisible(type == ItemContainerType.Bag);
		    }

		    int count = item.GetComponent<EquipInfoComponent>().EntryList.Count;
		    this.ScrollItemAttrs = this.AddUIScrollItems(this.ScrollItemAttrs, count);
		    this.View.E_AttrsLoopVerticalScrollRect.SetVisible(true,count);
		}
	}
}
