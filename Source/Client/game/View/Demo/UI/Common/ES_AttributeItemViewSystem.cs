
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[FriendOf(typeof(ES_AttributeItem))]
	public class ES_AttributeItemAwakeSystem : AwakeSystem<ES_AttributeItem,Transform> 
	{
		protected override void Awake(ES_AttributeItem self,Transform transform)
		{
			self.uiTransform = transform;
		}
	}


	[FriendOf(typeof(ES_AttributeItem))]
	public class ES_AttributeItemDestroySystem : DestroySystem<ES_AttributeItem> 
	{
		protected override void Destroy(ES_AttributeItem self)
		{
			self.DestroyWidget();
		}
	}
}
