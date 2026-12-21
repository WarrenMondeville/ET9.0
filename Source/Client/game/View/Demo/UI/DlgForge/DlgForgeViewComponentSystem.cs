
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgForgeViewComponent))]
	public class DlgForgeViewComponentAwakeSystem : AwakeSystem<DlgForgeViewComponent> 
	{
		protected override void Awake(DlgForgeViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgForgeViewComponent))]
	public class DlgForgeViewComponentDestroySystem : DestroySystem<DlgForgeViewComponent> 
	{
		protected override void Destroy(DlgForgeViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
