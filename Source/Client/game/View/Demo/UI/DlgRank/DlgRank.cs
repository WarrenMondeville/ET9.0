using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(RankInfo))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgRank :Entity,IAwake,IUILogic
	{

		public DlgRankViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRankViewComponent>();}
		public Dictionary<int, Scroll_Item_rank> ScrollItemRanks { get; set; } = new();

		public long Timer;

		    [Invoke(TimerInvokeType.RankUI)]
			public class RankUITimer: ATimer<DlgRank>
			{
		        protected override void Run(DlgRank t)
				{
					t?.RefreshRankInfo().NoContext();
				}
			}

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgRank>(this.View.E_closeButton);
		    this.View.E_RankLoopVerticalScrollRect.AddItemRefreshListener(this.OnrankItemLoopHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.RefreshRankInfo().NoContext();
		    this.Timer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(5000, TimerInvokeType.RankUI, this);
		}

		public void OnHideWindow()
		{
		    this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
		}

		public void OnrankItemLoopHandler(Transform trans, int index)
		{
		    Scroll_Item_rank scrollItemRank = this.ScrollItemRanks[index].BindTrans(trans);
		    RankInfo rankInfo = this.Root().GetComponent<RankComponent>().GetRankInfoByIndex(index);

		    int order = index + 1;
		    scrollItemRank.E_RankOrderText.SetText(order.ToString());
		    scrollItemRank.E_NameText.SetText(rankInfo.Name);
		    scrollItemRank.E_LevelText.SetText("LV."+ rankInfo.Count.ToString());
		}

		public async ETTask RefreshRankInfo()
		{
		    try
		    {
		        Scene ClientScene = this.Root();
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

		        int count = this.Root().GetComponent<RankComponent>().GetRankCount();
		        this.ScrollItemRanks = this.AddUIScrollItems(this.ScrollItemRanks, count);
		        this.View.E_RankLoopVerticalScrollRect.SetVisible(true, count);
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }
		}
	}
}
