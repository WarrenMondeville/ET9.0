using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgRank : Entity, IUILogic
    {
        public DlgRankViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgRankViewNode>();
        public long Timer;

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgRank>(this.View.CloseButton);
            this.View.RankList.Configure("res://Assets/UI/Items/Item_rank.tscn", minWidth: 480, minHeight: 44);
            this.View.RankList.AddItemRefreshListener(this.OnrankItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.RefreshRankInfo().Forget();
            this.Root().GetNode<TimerNode>().Remove(ref this.Timer);
            this.Timer = this.Root().GetNode<TimerNode>().NewRepeatedTimer(5000, TimerInvokeType.RankUI, this);
        }

        public void OnHideWindow()
        {
            this.Root().GetNode<TimerNode>().Remove(ref this.Timer);
        }

        public void OnrankItemLoopHandler(Control item, int index)
        {
            RankInfo rankInfo = this.Root().GetNode<RankNode>().GetRankInfoByIndex(index);
            if (rankInfo == null)
            {
                return;
            }
            item.Find<Label>("E_RankOrder")?.SetText((index + 1).ToString());
            item.Find<Label>("E_Name")?.SetText(rankInfo.Name);
            item.Find<Label>("E_Level")?.SetText("LV." + rankInfo.Count);
        }

        public async UniTask RefreshRankInfo()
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
                if (!clientScene.GetNode<UINode>().IsWindowVisible(WindowID.WindowID_Rank))
                {
                    return;
                }
                int count = clientScene.GetNode<RankNode>().GetRankCount();
                this.View.RankList.SetVisible(true, count);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
