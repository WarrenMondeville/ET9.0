
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgChatViewComponent))]
	public class DlgChatViewComponentAwakeSystem : AwakeSystem<DlgChatViewComponent> 
	{
		protected override void Awake(DlgChatViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgChatViewComponent))]
	public class DlgChatViewComponentDestroySystem : DestroySystem<DlgChatViewComponent> 
	{
		protected override void Destroy(DlgChatViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
