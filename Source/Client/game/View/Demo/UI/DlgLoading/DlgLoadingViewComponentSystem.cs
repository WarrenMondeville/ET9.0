
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgLoadingViewComponent))]
	public class DlgLoadingViewComponentAwakeSystem : AwakeSystem<DlgLoadingViewComponent> 
	{
		protected override void Awake(DlgLoadingViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgLoadingViewComponent))]
	public class DlgLoadingViewComponentDestroySystem : DestroySystem<DlgLoadingViewComponent> 
	{
		protected override void Destroy(DlgLoadingViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
