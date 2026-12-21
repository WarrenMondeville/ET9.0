using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgRank :Entity,IAwake,IUILogic
	{

		public DlgRankViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRankViewComponent>();}
		public Dictionary<int, Scroll_Item_rank> ScrollItemRanks { get; set; } = new();

		public long Timer;
	}
}
