using System;
using Godot;

namespace ET.Client
{
    public partial class DlgMainViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public Label LvText => this.root.Find<Label>("E_lv");
        public Label GoldText => this.root.Find<Label>("E_gold");
        public Label ExpText => this.root.Find<Label>("E_exp");
        public BaseButton RoleButton => this.root.Find<BaseButton>("E_role");
        public BaseButton ForgeButton => this.root.Find<BaseButton>("E_forge");
        public BaseButton AdventureButton => this.root.Find<BaseButton>("E_adventure");
        public BaseButton BagButton => this.root.Find<BaseButton>("E_bag");
        public BaseButton TaskButton => this.root.Find<BaseButton>("E_task");
        public BaseButton RankButton => this.root.Find<BaseButton>("E_rank");
        public BaseButton ChatButton => this.root.Find<BaseButton>("E_chat");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }

    public partial class DlgMain : Entity, IUILogic
    {
        public DlgMainViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgMainViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.RoleButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_RoleInfo));
            this.View.AdventureButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Adventure));
            this.View.BagButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Bag));
            this.View.ForgeButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Forge));
            this.View.TaskButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Task));
            this.View.RankButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Rank));
            this.View.ChatButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Chat));

            RedDotHelper.AddRedDotNodeView(this.Root(), "Role", this.View.RoleButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "Forge", this.View.ForgeButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "Task", this.View.TaskButton, false);
        }

        public void OnUnLoadWindow()
        {
            RedDotHelper.RemoveRedDotView(this.Root(), "Role");
            RedDotHelper.RemoveRedDotView(this.Root(), "Forge");
            RedDotHelper.RemoveRedDotView(this.Root(), "Task");
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh().NoContext();
        }

        public int GetMyUnitLevel()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));
            if (unit == null)
            {
                return 0;
            }
            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            return numeric?.GetAsInt(NumericType.Level) ?? 0;
        }

        public async ETTask Refresh()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));
            if (unit == null)
            {
                Log.Warning("DlgMain refresh skipped: my unit is not ready");
                return;
            }
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            if (numericComponent == null)
            {
                return;
            }
            this.View.LvText.SetText($"LV.{numericComponent.GetAsInt(NumericType.Level)}");
            this.View.GoldText.SetText(numericComponent.GetAsInt(NumericType.Gold).ToString());
            this.View.ExpText.SetText(numericComponent.GetAsInt(NumericType.Exp).ToString());
            await ETTask.CompletedTask;
        }

        public async ETTask OnMainButtonClickHandle(WindowID id)
        {
            await this.Root().GetComponent<UIComponent>().ShowWindowAsync(id);
        }
    }

    [AUIEvent(WindowID.WindowID_Main)]
    public class DlgMainEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgMainViewComponent>(); uiBaseWindow.AddComponent<DlgMain>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgMain>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgMain>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgMain>().OnUnLoadWindow(); }
    }

    public partial class DlgHelperViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public Label Tip => this.root.Find<Label>("E_Tip");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgHelper : Entity, IUILogic
    {
        public DlgHelperViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgHelperViewComponent>();
        public void RegisterUIEvent() { }
        public void ShowWindow(Entity contextData = null) { }
    }

    [AUIEvent(WindowID.WindowID_Helper)]
    public class DlgHelperEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgHelperViewComponent>(); uiBaseWindow.AddComponent<DlgHelper>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgHelper>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgHelper>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgLoading : Entity, IUILogic
    {
        public void RegisterUIEvent() { }
        public void ShowWindow(Entity contextData = null) { }
    }

    [AUIEvent(WindowID.WindowID_Loading)]
    public class DlgLoadingEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Fixed; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgLoading>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgLoading>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgLoading>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgRedDot : Entity, IUILogic
    {
        public void RegisterUIEvent() { }
        public void ShowWindow(Entity contextData = null) { }
    }

    [AUIEvent(WindowID.WindowID_RedDot)]
    public class DlgRedDotEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgRedDot>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRedDot>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgRedDot>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class ES_AttributeItem : Entity, IAwake<Control>, IDestroy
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

        public void Refresh(string numericValue)
        {
            this.root?.Find<Label>("E_AttributeValue")?.SetText(numericValue);
        }

        public void RegisterEvent(int numericType)
        {
            this.root?.Find<BaseButton>("E_Add")?.AddListenerAsync(() => this.RequestAddAttribute(numericType));
        }

        private async ETTask RequestAddAttribute(int numericType)
        {
            try
            {
                int errorCode = await NumericHelper.RequestAddAttributePoint(this.Root(), numericType);
                if (errorCode == ErrorCode.ERR_Success)
                {
                    Log.Debug("加点成功");
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            await ETTask.CompletedTask;
        }
    }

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
