using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgChat :Entity,IAwake,IUILogic
	{

		public DlgChatViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgChatViewComponent>();}
		public Dictionary<int, Scroll_Item_chat> ScrollItemChats { get; set; } = new();
	}
}
