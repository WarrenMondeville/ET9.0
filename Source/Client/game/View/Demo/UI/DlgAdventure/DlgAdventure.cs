using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgAdventure :Entity,IAwake,IUILogic
	{

		public DlgAdventureViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgAdventureViewComponent>();}

		public Dictionary<int, Scroll_Item_Level> ScrollItemLevels { get; set; } = new();

	}
}
