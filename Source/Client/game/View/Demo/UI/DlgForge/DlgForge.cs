using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgForge :Entity,IAwake,IUILogic
	{

		public DlgForgeViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgForgeViewComponent>();}

		public Dictionary<int, Scroll_Item_Production> ScrollItemProductions { get; set; } = new();

		public long MakeQueueTimer = 0;

		    [Invoke(TimerInvokeType.MakeQueueUI)]
		    public class MakeQueueUITimer: ATimer<DlgForge>
		    {
		        protected override void Run(DlgForge t)
		        {
		            if (t != null)
		            {
		                t.RefreshMakeQueue().NoContext();
		            }
		        }
		    }

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgForge>(this.View.E_closeButton);
		    this.View.E_ProductionLoopVerticalScrollRect.AddItemRefreshListener(this.OnProductionRefreshHandler);

		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.Refresh().NoContext();
		}

		public void HideWindow(Entity contextData = null)
		{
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
		    Production production = this.Root().GetComponent<ForgeComponent>().GetProductionByIndex(0);
		    await this.View.ES_MakeQueue1.Refresh(production);
		    production = this.Root().GetComponent<ForgeComponent>().GetProductionByIndex(1);
		    await this.View.ES_MakeQueue2.Refresh(production);
		    this.Root().GetComponent<TimerComponent>().Remove(ref this.MakeQueueTimer);
		    int count = this.Root().GetComponent<ForgeComponent>().GetMakingProductionQueueCount();
		    if (count > 0)
		    {
		        this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 1000, TimerInvokeType.MakeQueueUI, this);
		    }
		}

		public void RefreshProduction()
		{
		    int unitLevel = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root())).GetAsInt(NumericType.Level);

		    int count = ForgeProductionConfigCategory.Instance.GetProductionConfigCount(unitLevel);
		    this.ScrollItemProductions = this.AddUIScrollItems(this.ScrollItemProductions, count);
		    this.View.E_ProductionLoopVerticalScrollRect.SetVisible(true, count);
		}

		public void RefreshMaterialCount()
		{
		    NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
		    this.View.E_Mat1Text.SetText(numericComponent.GetAsInt(NumericType.Iron).ToString());
		    this.View.E_Mat2Text.SetText(numericComponent.GetAsInt(NumericType.Fur).ToString());
		}

		public void OnProductionRefreshHandler(Transform transform, int index)
		{
		    Scroll_Item_Production scrollItemProduction = this.ScrollItemProductions[index].BindTrans(transform);
		    NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
		    int unitLevel = numericComponent.GetAsInt(NumericType.Level);
		    var config = ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(unitLevel, index);

		    scrollItemProduction.ES_EquipItem.RefreshShowItem(config.ItemConfigId).NoContext();
		    scrollItemProduction.E_NameText.SetText(ItemConfigCategory.Instance.Get(config.ItemConfigId).Name);
		    scrollItemProduction.E_Mat1Text.SetText("");
		    scrollItemProduction.E_Mat2Text.SetText(config.ConsumeCount.ToString());

		    int materialCount = numericComponent.GetAsInt(config.ConsumId);
		    scrollItemProduction.E_MakeButton.interactable = materialCount >= config.ConsumeCount;
		    scrollItemProduction.E_MakeButton.AddListenerAsync(() => { return this.OnStartproductionhandler(config.Id); });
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
		        Log.Error(e.ToString());
		    }
		}
	}
}
