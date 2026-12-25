using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgForge : Entity, IUILogic
    {
        public DlgForgeViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgForgeViewComponent>();
        public long MakeQueueTimer;
        public ForgeQueueWidget Queue1 { get; private set; }
        public ForgeQueueWidget Queue2 { get; private set; }

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgForge>(this.View.CloseButton);
            this.View.ProductionList.Configure("res://Assets/UI/Items/Item_Production.tscn", minWidth: 620, minHeight: 90);
            this.View.ProductionList.AddItemRefreshListener(this.OnProductionRefreshHandler);
            this.Queue1 = this.AddChild<ForgeQueueWidget, Control>(this.View.Queue1Control);
            this.Queue2 = this.AddChild<ForgeQueueWidget, Control>(this.View.Queue2Control);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh().NoContext();
        }

        public async ETTask Refresh()
        {
            await this.RefreshMakeQueue();
            if (this.IsDisposed)
            {
                return;
            }
            this.RefreshProduction();
            this.RefreshMaterialCount();
        }

        public async ETTask RefreshMakeQueue()
        {
            ForgeComponent forge = this.Root().GetComponent<ForgeComponent>();
            await this.Queue1.Refresh(forge.GetProductionByIndex(0));
            await this.Queue2.Refresh(forge.GetProductionByIndex(1));
            this.Root().GetComponent<TimerComponent>().Remove(ref this.MakeQueueTimer);
            int count = forge.GetMakingProductionQueueCount();
            if (count > 0)
            {
                this.MakeQueueTimer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 1000, TimerInvokeType.MakeQueueUI, this);
            }
        }

        public void RefreshProduction()
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            int unitLevel = numeric.GetAsInt(NumericType.Level);
            int count = ForgeProductionConfigCategory.Instance.GetProductionConfigCount(unitLevel);
            this.View.ProductionList.SetVisible(true, count);
        }

        public void RefreshMaterialCount()
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            this.View.Mat1Text.SetText(numeric.GetAsInt(NumericType.Iron).ToString());
            this.View.Mat2Text.SetText(numeric.GetAsInt(NumericType.Fur).ToString());
        }

        public void OnProductionRefreshHandler(Control item, int index)
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            int unitLevel = numeric.GetAsInt(NumericType.Level);
            ForgeProductionConfig config = ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(unitLevel, index);
            if (config == null)
            {
                return;
            }
            ItemConfig itemConfig = ItemConfigCategory.Instance.Get(config.ItemConfigId);
            item.Find<TextureRect>("E_Icon")?.SetIcon(itemConfig != null ? itemConfig.Icon : null);
            item.Find<Label>("E_Name")?.SetText(itemConfig != null ? itemConfig.Name : "");
            item.Find<Label>("E_Mat1")?.SetText("");
            item.Find<Label>("E_Mat2")?.SetText(config.ConsumeCount.ToString());

            int materialCount = numeric.GetAsInt(config.ConsumId);
            BaseButton makeButton = item.Find<BaseButton>("E_Make");
            if (makeButton != null)
            {
                makeButton.Disabled = materialCount < config.ConsumeCount;
                makeButton.AddListenerAsync(() => this.OnStartproductionhandler(config.Id));
            }
        }

        public async ETTask OnStartproductionhandler(int productionConfigId)
        {
            try
            {
                int errorCode = await ForgeHelper.StartProduction(this.Root(), productionConfigId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                await this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
