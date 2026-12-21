
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_propAttr))]
	public class Scroll_Item_propAttrDestroySystem : DestroySystem<Scroll_Item_propAttr> 
	{
		protected override void Destroy( Scroll_Item_propAttr self )
		{
			self.DestroyWidget();
		}
	}
}
