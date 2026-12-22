
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgForgeViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Image E_BgImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_BgImage == null )
     			{
		    		this.m_E_BgImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg");
     			}
     			return this.m_E_BgImage;
     		}
     	}

		public ES_MakeQueue ES_MakeQueue1
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_makequeue1 == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/Content/ES_MakeQueue1");
		    	   this.m_es_makequeue1 = this.AddChild<ES_MakeQueue,Transform>(subTrans);
     			}
     			return this.m_es_makequeue1;
     		}
     	}

		public ES_MakeQueue ES_MakeQueue2
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_makequeue2 == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/Content/ES_MakeQueue2");
		    	   this.m_es_makequeue2 = this.AddChild<ES_MakeQueue,Transform>(subTrans);
     			}
     			return this.m_es_makequeue2;
     		}
     	}

		public UnityEngine.UI.LoopVerticalScrollRect E_ProductionLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ProductionLoopVerticalScrollRect == null )
     			{
		    		this.m_E_ProductionLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Production");
     			}
     			return this.m_E_ProductionLoopVerticalScrollRect;
     		}
     	}

		public UnityEngine.UI.Text E_Mat1Text
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_Mat1Text == null )
     			{
		    		this.m_E_Mat1Text = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Mat1");
     			}
     			return this.m_E_Mat1Text;
     		}
     	}

		public UnityEngine.UI.Text E_Mat2Text
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_Mat2Text == null )
     			{
		    		this.m_E_Mat2Text = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Mat2");
     			}
     			return this.m_E_Mat2Text;
     		}
     	}

		public UnityEngine.UI.Button E_closeButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_closeButton == null )
     			{
		    		this.m_E_closeButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/E_close");
     			}
     			return this.m_E_closeButton;
     		}
     	}

		public UnityEngine.UI.Image E_closeImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_closeImage == null )
     			{
		    		this.m_E_closeImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/E_close");
     			}
     			return this.m_E_closeImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_BgImage = null;
			this.m_es_makequeue1?.Dispose();
			this.m_es_makequeue1 = null;
			this.m_es_makequeue2?.Dispose();
			this.m_es_makequeue2 = null;
			this.m_E_ProductionLoopVerticalScrollRect = null;
			this.m_E_Mat1Text = null;
			this.m_E_Mat2Text = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_BgImage = null;
		private ES_MakeQueue m_es_makequeue1 { get; set; }
		private ES_MakeQueue m_es_makequeue2 { get; set; }
		private UnityEngine.UI.LoopVerticalScrollRect m_E_ProductionLoopVerticalScrollRect = null;
		private UnityEngine.UI.Text m_E_Mat1Text = null;
		private UnityEngine.UI.Text m_E_Mat2Text = null;
		private UnityEngine.UI.Button m_E_closeButton = null;
		private UnityEngine.UI.Image m_E_closeImage = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgForgeViewComponent_AwakeSystem: AwakeSystem<DlgForgeViewComponent>
		{
		    protected override void Awake(DlgForgeViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgForgeViewComponent_DestroySystem: DestroySystem<DlgForgeViewComponent>
		{
		    protected override void Destroy(DlgForgeViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
