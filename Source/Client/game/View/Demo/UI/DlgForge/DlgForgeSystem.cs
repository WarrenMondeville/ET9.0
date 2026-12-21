using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    //[Timer(TimerType.MakeQueueUI)]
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

    [FriendOf(typeof (DlgForge))]
    public static class DlgForgeSystem
    {
        public static void RegisterUIEvent(this DlgForge self)
        {
            self.RegisterCloseEvent<DlgForge>(self.View.E_closeButton);
            self.View.E_ProductionLoopVerticalScrollRect.AddItemRefreshListener(self.OnProductionRefreshHandler);
            
        }

        public static void ShowWindow(this DlgForge self, Entity contextData = null)
        {
            self.Refresh().NoContext();
        }

        public static void HideWindow(this DlgForge self, Entity contextData = null)
        {
        }

        public static async ETTask Refresh(this DlgForge self)
        {
            await self.RefreshMakeQueue();
            if (self.IsDisposed)
            {
                return;
            }
            self.RefreshProduction();
            self.RefreshMaterialCount();
        }

        public static async ETTask RefreshMakeQueue(this DlgForge self)
        {
            Production production = self.Root().GetComponent<ForgeComponent>().GetProductionByIndex(0);
            await self.View.ES_MakeQueue1.Refresh(production);
            production = self.Root().GetComponent<ForgeComponent>().GetProductionByIndex(1);
            await self.View.ES_MakeQueue2.Refresh(production);
            self.Root().GetComponent<TimerComponent>().Remove(ref self.MakeQueueTimer);
            int count = self.Root().GetComponent<ForgeComponent>().GetMakingProductionQueueCount();
            if (count > 0)
            {
                self.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 1000, TimerInvokeType.MakeQueueUI, self);
            }
        }

        public static void RefreshProduction(this DlgForge self)
        {
            int unitLevel = UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene()).GetAsInt(NumericType.Level);
            
            int count = ForgeProductionConfigCategory.Instance.GetProductionConfigCount(unitLevel);
            self.ScrollItemProductions = self.AddUIScrollItems(self.ScrollItemProductions, count);
            self.View.E_ProductionLoopVerticalScrollRect.SetVisible(true, count);
        }

        public static void RefreshMaterialCount(this DlgForge self)
        {
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene());
            self.View.E_Mat1Text.SetText(numericComponent.GetAsInt(NumericType.Iron).ToString());
            self.View.E_Mat2Text.SetText(numericComponent.GetAsInt(NumericType.Fur).ToString());
        }

        public static void OnProductionRefreshHandler(this DlgForge self, Transform transform, int index)
        {
            Scroll_Item_Production scrollItemProduction = self.ScrollItemProductions[index].BindTrans(transform);
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene());
            int unitLevel = numericComponent.GetAsInt(NumericType.Level);
            var config = ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(unitLevel, index);

            scrollItemProduction.ES_EquipItem.RefreshShowItem(config.ItemConfigId).NoContext();
            scrollItemProduction.E_NameText.SetText(ItemConfigCategory.Instance.Get(config.ItemConfigId).Name);
            scrollItemProduction.E_Mat1Text.SetText("");
            scrollItemProduction.E_Mat2Text.SetText(config.ConsumeCount.ToString());

            int materialCount = numericComponent.GetAsInt(config.ConsumId);
            scrollItemProduction.E_MakeButton.interactable = materialCount >= config.ConsumeCount;
            scrollItemProduction.E_MakeButton.AddListenerAsync(() => { return self.OnStartproductionhandler(config.Id); });
        }

        public static async ETTask OnStartproductionhandler(this DlgForge self, int productionConfigId)
        {
            try
            {
                int errorCode = await ForgeHelper.StartProduction(self.Root(), productionConfigId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                await self.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }
    }
}
