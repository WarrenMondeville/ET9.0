using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgServer :Entity,IAwake,IUILogic
	{

		public DlgServerViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgServerViewComponent>();} 

		public Dictionary<int, Scroll_Item_serverTest> ScrollItemServerTests { get; set; } = new();

	}
}
