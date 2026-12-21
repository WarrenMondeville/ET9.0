
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgRoleInfoViewComponent))]
	public class DlgRoleInfoViewComponentAwakeSystem : AwakeSystem<DlgRoleInfoViewComponent> 
	{
		protected override void Awake(DlgRoleInfoViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgRoleInfoViewComponent))]
	public class DlgRoleInfoViewComponentDestroySystem : DestroySystem<DlgRoleInfoViewComponent> 
	{
		protected override void Destroy(DlgRoleInfoViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
