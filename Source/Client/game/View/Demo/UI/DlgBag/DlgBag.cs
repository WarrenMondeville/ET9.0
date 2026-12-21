using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgBag :Entity,IAwake,IUILogic
	{

		public DlgBagViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgBagViewComponent>();}

		public Dictionary<int, Scroll_Item_bagItem> ScrollItemBagItems { get; set; } = new();

		public ItemType CurrentItemType;

		public int CurrentPageIndex = 0;

	}
}
