
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgRedDotViewComponent))]
	public class DlgRedDotViewComponentAwakeSystem : AwakeSystem<DlgRedDotViewComponent> 
	{
		protected override void Awake(DlgRedDotViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgRedDotViewComponent))]
	public class DlgRedDotViewComponentDestroySystem : DestroySystem<DlgRedDotViewComponent> 
	{
		protected override void Destroy(DlgRedDotViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
