using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
	//[Timer(TimerType.RankUI)]
    [Invoke(TimerInvokeType.RankUI)]
	public class RankUITimer: ATimer<DlgRank>
	{
        protected override void Run(DlgRank t)
		{
			t?.RefreshRankInfo().NoContext();
		}
	}


    [FriendOf(typeof(DlgRank))]
    [FriendOf(typeof(RankInfo))]
    public static class DlgRankSystem
    {

        public static void RegisterUIEvent(this DlgRank self)
        {
            self.RegisterCloseEvent<DlgRank>(self.View.E_closeButton);
            self.View.E_RankLoopVerticalScrollRect.AddItemRefreshListener(self.OnrankItemLoopHandler);
        }

        public static void ShowWindow(this DlgRank self, Entity contextData = null)
        {
            self.RefreshRankInfo().NoContext();
            self.Timer = self.Root().GetComponent<TimerComponent>().NewRepeatedTimer(5000, TimerInvokeType.RankUI, self);
        }

        public static void OnHideWindow(this DlgRank self)
        {
            self.Root().GetComponent<TimerComponent>().Remove(ref self.Timer);
        }

        public static void OnrankItemLoopHandler(this DlgRank self, Transform trans, int index)
        {
            Scroll_Item_rank scrollItemRank = self.ScrollItemRanks[index].BindTrans(trans);
            RankInfo rankInfo = self.Root().GetComponent<RankComponent>().GetRankInfoByIndex(index);

            int order = index + 1;
            scrollItemRank.E_RankOrderText.SetText(order.ToString());
            scrollItemRank.E_NameText.SetText(rankInfo.Name);
            scrollItemRank.E_LevelText.SetText("LV."+ rankInfo.Count.ToString()); 
        }

        public static async ETTask RefreshRankInfo(this DlgRank self)
        {
            try
            {
                Scene ClientScene = self.Root();
                int errorCode = await RankHelper.GetRankInfo(ClientScene);

                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
 
                if (!ClientScene.GetComponent<UIComponent>().IsWindowVisible(WindowID.WindowID_Rank))
                {
                    return;
                }

                int count = self.Root().GetComponent<RankComponent>().GetRankCount();
                self.ScrollItemRanks = self.AddUIScrollItems(self.ScrollItemRanks, count);
                self.View.E_RankLoopVerticalScrollRect.SetVisible(true, count);
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }
    }
}
