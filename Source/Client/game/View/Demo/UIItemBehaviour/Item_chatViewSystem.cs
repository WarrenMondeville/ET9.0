
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_chat))]
	public class Scroll_Item_chatDestroySystem : DestroySystem<Scroll_Item_chat> 
	{
		protected override void Destroy( Scroll_Item_chat self )
		{
			self.DestroyWidget();
		}
	}
}
