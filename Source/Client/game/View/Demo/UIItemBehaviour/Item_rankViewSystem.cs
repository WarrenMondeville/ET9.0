
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_rank))]
	public class Scroll_Item_rankDestroySystem : DestroySystem<Scroll_Item_rank> 
	{
		protected override void Destroy( Scroll_Item_rank self )
		{
			self.DestroyWidget();
		}
	}
}
