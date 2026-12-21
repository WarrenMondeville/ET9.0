
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(ESReuseUI))]
	public class ESReuseUIAwakeSystem : AwakeSystem<ESReuseUI,Transform> 
	{
		protected override void Awake(ESReuseUI self,Transform transform)
		{
			self.uiTransform = transform;
		}
	}


	[FriendOf(typeof(ESReuseUI))]
	public class ESReuseUIDestroySystem : DestroySystem<ESReuseUI> 
	{
		protected override void Destroy(ESReuseUI self)
		{
			self.DestroyWidget();
		}
	}
}
