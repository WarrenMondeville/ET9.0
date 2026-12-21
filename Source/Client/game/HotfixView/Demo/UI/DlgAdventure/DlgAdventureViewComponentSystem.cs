
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgAdventureViewComponent))]
	public class DlgAdventureViewComponentAwakeSystem : AwakeSystem<DlgAdventureViewComponent> 
	{
		protected override void Awake(DlgAdventureViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgAdventureViewComponent))]
	public class DlgAdventureViewComponentDestroySystem : DestroySystem<DlgAdventureViewComponent> 
	{
		protected override void Destroy(DlgAdventureViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
