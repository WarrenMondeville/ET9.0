using System;

namespace ET.Client
{
    [FriendOf(typeof (ES_MakeQueue))]
    [FriendOf(typeof (Production))]
    public static class ES_MakeQueueSystem
    {
        public static async ETTask Refresh(this ES_MakeQueue self, Production production)
        {
            if (production == null || !production.IsMakingState())
            {
                self.uiTransform.SetVisible(false);
                return;
            }

            self.uiTransform.SetVisible(true);
            int itemConfigId = ForgeProductionConfigCategory.Instance.Get(production.ConfigId).ItemConfigId;
            await self.ES_EquipItem.RefreshShowItem(itemConfigId);
            if (self.IsDisposed)
            {
                return;
            }

            bool isCanRecive = production.IsMakingTimeOver() && production.IsMakingState();

            self.E_LeftTimeText.SetText(production.GetRemainTimeStr());
            self.E_MakeTimeSlider.value = production.GetRemainTimeValue();

            self.E_MakeTimeSlider.SetVisible(!isCanRecive);
            self.E_LeftTimeText.SetVisible(!isCanRecive);
            self.E_ReciveButton.SetVisible(isCanRecive);
            self.E_ReciveButton.AddListenerAsync(() => { return self.OnReciveButtonHandler(production.Id); });
        }

        public static async ETTask OnReciveButtonHandler(this ES_MakeQueue self, long productionId)
        {
            try
            {
                int errorCode = await ForgeHelper.RecievedProductionItem(self.Root(), productionId);
                if (errorCode!= ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgForge>().RefreshMakeQueue();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }

            await ETTask.CompletedTask;
        }
    }
}
