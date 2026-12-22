
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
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

		public UnityEngine.UI.Text ELabel_Test2Text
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
		    		this.m_ELabel_Test2Text = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"ELabel_Test2");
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
		private UnityEngine.UI.Text m_ELabel_Test2Text = null;
		public Transform uiTransform = null;

		public void SetLabelContent(string message)
		{
		    this.ELabel_Test2Text.text = message;
		}

		private void Awake(Transform transform)
		{
			this.uiTransform = transform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class ESCommonUI_UnityEngine_Transform_AwakeSystem: AwakeSystem<ESCommonUI, UnityEngine.Transform>
		{
		    protected override void Awake(ESCommonUI self, UnityEngine.Transform transform)
		    {
		        self.Awake(transform);
		    }
		}

		public class ESCommonUI_DestroySystem: DestroySystem<ESCommonUI>
		{
		    protected override void Destroy(ESCommonUI self)
		    {
		        self.Destroy();
		    }
		}
	}
}
