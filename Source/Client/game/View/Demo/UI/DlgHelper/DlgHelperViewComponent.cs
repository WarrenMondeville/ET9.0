
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class DlgHelperViewComponent : Entity,IAwake,IDestroy
	{
		public TMPro.TextMeshProUGUI E_TipText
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
		    		this.m_E_TipText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Tip");
     			}
     			return this.m_E_TipText;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_TipText = null;
			this.uiTransform = null;
		}

		private TMPro.TextMeshProUGUI m_E_TipText = null;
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
