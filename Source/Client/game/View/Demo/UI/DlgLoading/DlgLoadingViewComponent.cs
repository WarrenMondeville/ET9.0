
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class DlgLoadingViewComponent : Entity,IAwake,IDestroy
	{
		public void DestroyWidget()
		{
			this.uiTransform = null;
		}

		public Transform uiTransform = null;

		public void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		public void Destroy()
		{
			this.DestroyWidget();
		}


	}
}
