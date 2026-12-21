
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(ESCommonUI))]
	public class ESCommonUIAwakeSystem : AwakeSystem<ESCommonUI,Transform> 
	{
		protected override void Awake(ESCommonUI self,Transform transform)
		{
			self.uiTransform = transform;
		}
	}


	[FriendOf(typeof(ESCommonUI))]
	public class ESCommonUIDestroySystem : DestroySystem<ESCommonUI> 
	{
		protected override void Destroy(ESCommonUI self)
		{
			self.DestroyWidget();
		}
	}
}
