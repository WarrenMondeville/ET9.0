
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgLoadingViewComponent : Entity,IAwake,IDestroy
	{
		public void DestroyWidget()
		{
			this.uiTransform = null;
		}

		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgLoadingViewComponent_AwakeSystem: AwakeSystem<DlgLoadingViewComponent>
		{
		    protected override void Awake(DlgLoadingViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgLoadingViewComponent_DestroySystem: DestroySystem<DlgLoadingViewComponent>
		{
		    protected override void Destroy(DlgLoadingViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
