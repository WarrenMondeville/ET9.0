
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgHelperViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Text E_TipText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_TipText == null )
     			{
		    		this.m_E_TipText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Tip");
     			}
     			return this.m_E_TipText;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_TipText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_TipText = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgHelperViewComponent_AwakeSystem: AwakeSystem<DlgHelperViewComponent>
		{
		    protected override void Awake(DlgHelperViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgHelperViewComponent_DestroySystem: DestroySystem<DlgHelperViewComponent>
		{
		    protected override void Destroy(DlgHelperViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
