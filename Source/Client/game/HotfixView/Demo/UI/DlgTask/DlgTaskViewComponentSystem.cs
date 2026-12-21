
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgTaskViewComponent))]
	public class DlgTaskViewComponentAwakeSystem : AwakeSystem<DlgTaskViewComponent> 
	{
		protected override void Awake(DlgTaskViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgTaskViewComponent))]
	public class DlgTaskViewComponentDestroySystem : DestroySystem<DlgTaskViewComponent> 
	{
		protected override void Destroy(DlgTaskViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
