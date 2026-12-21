
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgRolesViewComponent))]
	public class DlgRolesViewComponentAwakeSystem : AwakeSystem<DlgRolesViewComponent> 
	{
		protected override void Awake(DlgRolesViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgRolesViewComponent))]
	public class DlgRolesViewComponentDestroySystem : DestroySystem<DlgRolesViewComponent> 
	{
		protected override void Destroy(DlgRolesViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
