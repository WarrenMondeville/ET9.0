using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgRoleInfo :Entity,IAwake,IUILogic
	{

		public DlgRoleInfoViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRoleInfoViewComponent>();} 

		public Dictionary<int, Scroll_Item_attr> ScrollItemAttrs { get; set; } = new();

	}
}
