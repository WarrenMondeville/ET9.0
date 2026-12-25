using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgBagViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public BaseButton WeaponTab => this.root.Find<BaseButton>("E_Weapon");
        public BaseButton ArmorTab => this.root.Find<BaseButton>("E_Armor");
        public BaseButton RingTab => this.root.Find<BaseButton>("E_Ring");
        public BaseButton PropTab => this.root.Find<BaseButton>("E_Prop");
        public BaseButton PreviousButton => this.root.Find<BaseButton>("E_Previious");
        public BaseButton NextButton => this.root.Find<BaseButton>("E_Next");
        public Label PageText => this.root.Find<Label>("E_Page");
        public UIList List => this.root.Find<UIList>("E_BagItems");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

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

    [AUIEvent(WindowID.WindowID_Bag)]
    public class DlgBagEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgBagViewComponent>(); uiBaseWindow.AddComponent<DlgBag>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgBag>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgBag>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgBag>().HideWindow(); }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgItemPropViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseMaskButton => this.root.Find<BaseButton>("E_CloseMask");
        public TextureRect Icon => this.root.Find<TextureRect>("E_Icon");
        public Label NameText => this.root.Find<Label>("E_Name");
        public Label DesText => this.root.Find<Label>("E_Des");
        public Label PriceText => this.root.Find<Label>("E_Price");
        public Label ScoreText => this.root.Find<Label>("E_Score");
        public BaseButton EquipButton => this.root.Find<BaseButton>("E_Equip");
        public BaseButton UnEquipButton => this.root.Find<BaseButton>("E_UnEquip");
        public BaseButton SellButton => this.root.Find<BaseButton>("E_Sell");
        public UIList AttrsList => this.root.Find<UIList>("E_Attrs");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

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

    [AUIEvent(WindowID.WindowID_ItemProp)]
    public class DlgItemPropEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgItemPropViewComponent>(); uiBaseWindow.AddComponent<DlgItemProp>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgItemProp>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgItemProp>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgRoleInfoViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public Label PowerText => this.root.Find<Label>("E_power");
        public Label AttributePointText => this.root.Find<Label>("E_attributePoint");
        public BaseButton UpLevelButton => this.root.Find<BaseButton>("E_UpLevel");
        public Control AttributeItem0 => this.root.Find<Control>("ES_AttributeItem");
        public Control AttributeItem1 => this.root.Find<Control>("ES_AttributeItem1");
        public Control AttributeItem2 => this.root.Find<Control>("ES_AttributeItem2");
        public Control AttributeItem3 => this.root.Find<Control>("ES_AttributeItem3");
        public Control EquipItemHead => this.root.Find<Control>("ES_EquipItem_Head");
        public Control EquipItemClothes => this.root.Find<Control>("ES_EquipItem_Clothes");
        public Control EquipItemShoes => this.root.Find<Control>("ES_EquipItem_Shoes");
        public Control EquipItemRing => this.root.Find<Control>("ES_EquipItem_Ring");
        public Control EquipItemWeapon => this.root.Find<Control>("ES_EquipItem_Weapon");
        public Control EquipItemShield => this.root.Find<Control>("ES_EquipItem_Shield");
        public UIList AttrsList => this.root.Find<UIList>("E_attrs");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgRoleInfo : Entity, IUILogic
    {
        public DlgRoleInfoViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgRoleInfoViewComponent>();
        public ES_AttributeItem AttributeItem0 { get; private set; }
        public ES_AttributeItem AttributeItem1 { get; private set; }
        public ES_AttributeItem AttributeItem2 { get; private set; }
        public ES_AttributeItem AttributeItem3 { get; private set; }
        public ES_EquipItem EquipHead { get; private set; }
        public ES_EquipItem EquipClothes { get; private set; }
        public ES_EquipItem EquipShoes { get; private set; }
        public ES_EquipItem EquipRing { get; private set; }
        public ES_EquipItem EquipWeapon { get; private set; }
        public ES_EquipItem EquipShield { get; private set; }

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgRoleInfo>(this.View.CloseButton);
            this.AttributeItem0 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem0);
            this.AttributeItem1 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem1);
            this.AttributeItem2 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem2);
            this.AttributeItem3 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem3);
            this.AttributeItem0.RegisterEvent(NumericType.Power);
            this.AttributeItem1.RegisterEvent(NumericType.PhysicStrength);
            this.AttributeItem2.RegisterEvent(NumericType.Agile);
            this.AttributeItem3.RegisterEvent(NumericType.Spirit);

            this.EquipHead = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemHead);
            this.EquipClothes = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemClothes);
            this.EquipShoes = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemShoes);
            this.EquipRing = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemRing);
            this.EquipWeapon = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemWeapon);
            this.EquipShield = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemShield);
            this.EquipHead.RegisterEventHandler(EquipPosition.Head);
            this.EquipClothes.RegisterEventHandler(EquipPosition.Clothes);
            this.EquipShoes.RegisterEventHandler(EquipPosition.Shoes);
            this.EquipRing.RegisterEventHandler(EquipPosition.Ring);
            this.EquipWeapon.RegisterEventHandler(EquipPosition.Weapon);
            this.EquipShield.RegisterEventHandler(EquipPosition.Shield);

            this.View.UpLevelButton.AddListenerAsync(this.OnUpRoleLevelHandler);
            this.View.AttrsList.Configure("res://Assets/UI/Items/Item_attr.tscn", minWidth: 400, minHeight: 32);
            this.View.AttrsList.AddItemRefreshListener(this.OnAttrbuteItemRefreshHandler);

            RedDotHelper.AddRedDotNodeView(this.Root(), "UpLevelButton", this.View.UpLevelButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "AddAttribute", this.View.AttributePointText, false);
        }

        public void OnUnLoadWindow()
        {
            RedDotHelper.RemoveRedDotView(this.Root(), "UpLevelButton");
            RedDotHelper.RemoveRedDotView(this.Root(), "AddAttribute");
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
            this.RefreshEquipshowItems().NoContext();
        }

        public async ETTask RefreshEquipshowItems()
        {
            await this.EquipHead.RefreshShowItem(EquipPosition.Head);
            await this.EquipClothes.RefreshShowItem(EquipPosition.Clothes);
            await this.EquipShoes.RefreshShowItem(EquipPosition.Shoes);
            await this.EquipRing.RefreshShowItem(EquipPosition.Ring);
            await this.EquipWeapon.RefreshShowItem(EquipPosition.Weapon);
            await this.EquipShield.RefreshShowItem(EquipPosition.Shield);
        }

        public void Refresh()
        {
            Scene currentScene = CurrentScenesComponent.CurrentScene(this.Root());
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(currentScene);
            if (numericComponent == null)
            {
                Log.Warning("DlgRoleInfo refresh skipped: my unit numeric not ready");
                return;
            }
            this.View.PowerText.SetText($"战力值: {numericComponent.GetAsLong(NumericType.CombatEffectiveness)}");
            this.View.AttributePointText.SetText(numericComponent.GetAsInt(NumericType.AttributePoint).ToString());

            this.AttributeItem0.Refresh($"力量: {numericComponent.GetAsLong(NumericType.Power)}");
            this.AttributeItem1.Refresh($"体力: {numericComponent.GetAsLong(NumericType.PhysicStrength)}");
            this.AttributeItem2.Refresh($"敏捷: {numericComponent.GetAsLong(NumericType.Agile)}");
            this.AttributeItem3.Refresh($"精神: {numericComponent.GetAsLong(NumericType.Spirit)}");

            int count = PlayerNumericConfigCategory.Instance.GetShowConfigCount();
            this.View.AttrsList.SetVisible(true, count);
        }

        public void OnAttrbuteItemRefreshHandler(Control item, int index)
        {
            PlayerNumericConfig config = PlayerNumericConfigCategory.Instance.GetConfigByIndex(index);
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (config == null || numericComponent == null)
            {
                return;
            }
            string value = numericComponent.GetAsLong(config.Id) + (config.isPercent == 0 ? "" : "%");
            item.Find<Label>("E_attrdes")?.SetText($"{config.Name}:{value}");
        }

        public async ETTask OnUpRoleLevelHandler()
        {
            await NumericHelper.RequestUpRoleLevel(this.Root());
            this.Refresh();
        }
    }

    [AUIEvent(WindowID.WindowID_RoleInfo)]
    public class DlgRoleInfoEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgRoleInfoViewComponent>(); uiBaseWindow.AddComponent<DlgRoleInfo>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRoleInfo>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgRoleInfo>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRoleInfo>().OnUnLoadWindow(); }
    }
}
