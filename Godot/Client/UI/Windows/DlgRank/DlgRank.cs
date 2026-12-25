using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgRank : Entity, IUILogic
    {
        public DlgRankViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgRankViewComponent>();
        public long Timer;

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgRank>(this.View.CloseButton);
            this.View.RankList.Configure("res://Assets/UI/Items/Item_rank.tscn", minWidth: 480, minHeight: 44);
            this.View.RankList.AddItemRefreshListener(this.OnrankItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.RefreshRankInfo().NoContext();
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
            this.Timer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(5000, TimerInvokeType.RankUI, this);
        }

        public void OnHideWindow()
        {
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
        }

        public void OnrankItemLoopHandler(Control item, int index)
        {
            RankInfo rankInfo = this.Root().GetComponent<RankComponent>().GetRankInfoByIndex(index);
            if (rankInfo == null)
            {
                return;
            }
            item.Find<Label>("E_RankOrder")?.SetText((index + 1).ToString());
            item.Find<Label>("E_Name")?.SetText(rankInfo.Name);
            item.Find<Label>("E_Level")?.SetText("LV." + rankInfo.Count);
        }

        public async ETTask RefreshRankInfo()
        {
            try
            {
                Scene clientScene = this.Root();
                int errorCode = await RankHelper.GetRankInfo(clientScene);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                if (!clientScene.GetComponent<UIComponent>().IsWindowVisible(WindowID.WindowID_Rank))
                {
                    return;
                }
                int count = clientScene.GetComponent<RankComponent>().GetRankCount();
                this.View.RankList.SetVisible(true, count);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
