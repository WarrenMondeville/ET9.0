
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_serverTest))]
	public class Scroll_Item_serverTestDestroySystem : DestroySystem<Scroll_Item_serverTest> 
	{
		protected override void Destroy( Scroll_Item_serverTest self )
		{
			self.DestroyWidget();
		}
	}
}
