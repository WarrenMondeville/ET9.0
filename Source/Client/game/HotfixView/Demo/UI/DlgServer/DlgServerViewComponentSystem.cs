
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgServerViewComponent))]
	public class DlgServerViewComponentAwakeSystem : AwakeSystem<DlgServerViewComponent> 
	{
		protected override void Awake(DlgServerViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgServerViewComponent))]
	public class DlgServerViewComponentDestroySystem : DestroySystem<DlgServerViewComponent> 
	{
		protected override void Destroy(DlgServerViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
