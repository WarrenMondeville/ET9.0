
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(Scroll_Item_Task))]
	public class Scroll_Item_TaskDestroySystem : DestroySystem<Scroll_Item_Task> 
	{
		protected override void Destroy( Scroll_Item_Task self )
		{
			self.DestroyWidget();
		}
	}
}
