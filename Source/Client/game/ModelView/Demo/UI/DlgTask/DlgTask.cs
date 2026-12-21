using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgTask :Entity,IAwake,IUILogic
	{

		public DlgTaskViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgTaskViewComponent>();}

		public Dictionary<int, Scroll_Item_Task> ScrollItemTasks { get; set; } = new();

	}
}
