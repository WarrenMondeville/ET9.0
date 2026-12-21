
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(DlgRankViewComponent))]
	public class DlgRankViewComponentAwakeSystem : AwakeSystem<DlgRankViewComponent> 
	{
		protected override void Awake(DlgRankViewComponent self)
		{
			self.uiTransform = self.GetParent<UIBaseWindow>().uiTransform;
		}
	}


	[FriendOf(typeof(DlgRankViewComponent))]
	public class DlgRankViewComponentDestroySystem : DestroySystem<DlgRankViewComponent> 
	{
		protected override void Destroy(DlgRankViewComponent self)
		{
			self.DestroyWidget();
		}
	}
}
