
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_test))]
	public class Scroll_Item_testDestroySystem : DestroySystem<Scroll_Item_test> 
	{
		protected override void Destroy( Scroll_Item_test self )
		{
			self.DestroyWidget();
		}
	}
}
