using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgBag : Entity, IUILogic
    {
        public DlgBagViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgBagViewComponent>();
        public ItemType CurrentItemType;
        public int CurrentPageIndex;

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgBag>(this.View.CloseButton);
            this.View.WeaponTab.AddListener(() => this.OnTopToggleSelectHandler(ItemType.Weapon));
            this.View.ArmorTab.AddListener(() => this.OnTopToggleSelectHandler(ItemType.Armor));
            this.View.RingTab.AddListener(() => this.OnTopToggleSelectHandler(ItemType.Ring));
            this.View.PropTab.AddListener(() => this.OnTopToggleSelectHandler(ItemType.Prop));
            this.View.NextButton.AddListener(this.OnNextPageHandler);
            this.View.PreviousButton.AddListener(this.OnPreviousPageHandler);

            this.View.List.Configure("res://Assets/UI/Items/Item_bagItem.tscn", gridColumns: 5, minWidth: 120, minHeight: 112);
            this.View.List.AddItemRefreshListener(this.OnLoopItemRefreshHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.CurrentItemType = ItemType.Weapon;
            this.CurrentPageIndex = 0;
            this.Refresh();
        }

        public void HideWindow()
        {
            this.View.List?.SetVisible(false, 0);
        }

        public void Refresh()
        {
            this.RefreshItems();
            this.RefreshPageIndexInfo();
        }

        public void RefreshItems()
        {
            List<Item> items = this.Root().GetComponent<BagComponent>().GetItemsByType(this.CurrentItemType);
            int showCount = items == null ? 0 : items.Count - this.CurrentPageIndex * 30;
            showCount = Math.Min(30, Math.Max(0, showCount));
            this.View.List.SetVisible(true, showCount);
        }

        public void RefreshPageIndexInfo()
        {
            int itemCount = this.Root().GetComponent<BagComponent>().GetItemCountByType(this.CurrentItemType);
            int maxShowCount = this.CurrentPageIndex * 30 + 30;
            this.View.PreviousButton.Disabled = this.CurrentPageIndex == 0;
            this.View.NextButton.Disabled = itemCount <= maxShowCount;
            int maxPageIndex = Math.Max(1, (itemCount + 29) / 30);
            this.View.PageText.SetText($"{this.CurrentPageIndex + 1} / {maxPageIndex}");
        }

        public void OnLoopItemRefreshHandler(Control item, int index)
        {
            List<Item> itemList = this.Root().GetComponent<BagComponent>().GetItemsByType(this.CurrentItemType);
            int realIndex = this.CurrentPageIndex * 30 + index;
            if (itemList == null || realIndex < 0 || realIndex >= itemList.Count)
            {
                return;
            }
            Item bagItem = itemList[realIndex];
            item.Find<TextureRect>("E_Icon")?.SetIcon(bagItem.Config.Icon);
            BaseButton quality = item.Find<BaseButton>("E_Quality");
            if (quality != null)
            {
                quality.TooltipText = bagItem.Config.Name;
            }
            quality?.AddListenerAsync(async () =>
            {
                UIComponent ui = this.Root().GetComponent<UIComponent>();
                await ui.ShowWindowAsync(WindowID.WindowID_ItemProp);
                DlgItemProp logic = ui.GetDlgLogic<DlgItemProp>();
                if (logic != null)
                {
                    Item current = this.Root().GetComponent<BagComponent>().GetItemById(bagItem.Id);
                    if (current != null)
                    {
                        await logic.RefreshInfo(current, ItemContainerType.Bag);
                    }
                }
            });
        }

        public void OnTopToggleSelectHandler(ItemType itemType)
        {
            this.CurrentItemType = itemType;
            this.CurrentPageIndex = 0;
            this.Refresh();
        }

        public void OnNextPageHandler()
        {
            int itemCount = this.Root().GetComponent<BagComponent>().GetItemCountByType(this.CurrentItemType);
            if ((this.CurrentPageIndex + 1) * 30 < itemCount)
            {
                this.CurrentPageIndex++;
                this.Refresh();
            }
        }

        public void OnPreviousPageHandler()
        {
            if (this.CurrentPageIndex > 0)
            {
                this.CurrentPageIndex--;
                this.Refresh();
            }
        }
    }
}
