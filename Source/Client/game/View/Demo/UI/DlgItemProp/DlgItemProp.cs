using System.Collections.Generic;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgItemProp :Entity,IAwake,IUILogic
	{
		public long itemId;

		public DlgItemPropViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgItemPropViewComponent>();}
		public ItemContainerType ItemContainerType;

		public Dictionary<int, Scroll_Item_propAttr> ScrollItemAttrs { get; set; } = new();
	}
}
