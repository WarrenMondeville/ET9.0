
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class ESReuseUI : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy
	{
		public UnityEngine.UI.Image EImage_testImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_EImage_testImage == null )
     			{
		    		this.m_EImage_testImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EImage_test");
     			}
     			return this.m_EImage_testImage;
     		}
     	}

		public TMPro.TextMeshProUGUI ELabel_testText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_ELabel_testText == null )
     			{
		    		this.m_ELabel_testText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"ELabel_test");
     			}
     			return this.m_ELabel_testText;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_EImage_testImage = null;
			this.m_ELabel_testText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_EImage_testImage = null;
		private TMPro.TextMeshProUGUI m_ELabel_testText = null;
		public Transform uiTransform = null;

		public void TestFunction(string content)
		{
		    this.ELabel_testText.text = content;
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
