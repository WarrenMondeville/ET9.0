
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class ESCommonUI : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy
	{
		public UnityEngine.UI.Image EImage_Test1Image
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_EImage_Test1Image == null )
     			{
		    		this.m_EImage_Test1Image = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EImage_Test1");
     			}
     			return this.m_EImage_Test1Image;
     		}
     	}

		public TMPro.TextMeshProUGUI ELabel_Test2Text
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_ELabel_Test2Text == null )
     			{
		    		this.m_ELabel_Test2Text = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"ELabel_Test2");
     			}
     			return this.m_ELabel_Test2Text;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_EImage_Test1Image = null;
			this.m_ELabel_Test2Text = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_EImage_Test1Image = null;
		private TMPro.TextMeshProUGUI m_ELabel_Test2Text = null;
		public Transform uiTransform = null;

		public void SetLabelContent(string message)
		{
		    this.ELabel_Test2Text.text = message;
		}

		public void Awake(Transform transform)
		{
			this.uiTransform = transform;
		}

		public void Destroy()
		{
			this.DestroyWidget();
		}


	}
}
