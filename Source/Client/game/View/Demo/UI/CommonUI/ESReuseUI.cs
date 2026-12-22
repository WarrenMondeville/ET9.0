
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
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

		public UnityEngine.UI.Text ELabel_testText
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
		    		this.m_ELabel_testText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"ELabel_test");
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
		private UnityEngine.UI.Text m_ELabel_testText = null;
		public Transform uiTransform = null;

		public void TestFunction(string content)
		{
		    this.ELabel_testText.text = content;
		}

		private void Awake(Transform transform)
		{
			this.uiTransform = transform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class ESReuseUI_UnityEngine_Transform_AwakeSystem: AwakeSystem<ESReuseUI, UnityEngine.Transform>
		{
		    protected override void Awake(ESReuseUI self, UnityEngine.Transform transform)
		    {
		        self.Awake(transform);
		    }
		}

		public class ESReuseUI_DestroySystem: DestroySystem<ESReuseUI>
		{
		    protected override void Destroy(ESReuseUI self)
		    {
		        self.Destroy();
		    }
		}
	}
}
