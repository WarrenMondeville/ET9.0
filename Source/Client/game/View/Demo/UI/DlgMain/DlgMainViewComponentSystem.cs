
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgMainViewComponent))]
	public class DlgMainViewComponentAwakeSystem : AwakeSystem<DlgMainViewComponent> 
	{
		protected override void Awake(DlgMainViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgMainViewComponent))]
	public class DlgMainViewComponentDestroySystem : DestroySystem<DlgMainViewComponent> 
	{
		protected override void Destroy(DlgMainViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
