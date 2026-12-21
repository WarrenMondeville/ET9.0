using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgForge :Entity,IAwake,IUILogic
	{

		public DlgForgeViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgForgeViewComponent>();}

		public Dictionary<int, Scroll_Item_Production> ScrollItemProductions { get; set; } = new();

		public long MakeQueueTimer = 0;

	}
}
