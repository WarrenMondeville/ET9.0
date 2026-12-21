
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgItemPropViewComponent))]
	public class DlgItemPropViewComponentAwakeSystem : AwakeSystem<DlgItemPropViewComponent> 
	{
		protected override void Awake(DlgItemPropViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgItemPropViewComponent))]
	public class DlgItemPropViewComponentDestroySystem : DestroySystem<DlgItemPropViewComponent> 
	{
		protected override void Destroy(DlgItemPropViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
