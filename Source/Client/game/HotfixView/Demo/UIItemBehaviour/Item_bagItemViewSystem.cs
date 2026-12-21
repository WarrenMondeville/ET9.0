
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_bagItem))]
	public class Scroll_Item_bagItemDestroySystem : DestroySystem<Scroll_Item_bagItem> 
	{
		protected override void Destroy( Scroll_Item_bagItem self )
		{
			self.DestroyWidget();
		}
	}
}
