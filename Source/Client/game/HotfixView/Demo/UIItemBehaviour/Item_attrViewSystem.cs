
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_attr))]
	public class Scroll_Item_attrDestroySystem : DestroySystem<Scroll_Item_attr> 
	{
		protected override void Destroy( Scroll_Item_attr self )
		{
			self.DestroyWidget();
		}
	}
}
