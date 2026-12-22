
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgTaskViewComponent : Entity,IAwake,IDestroy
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

		public UnityEngine.UI.LoopVerticalScrollRect E_TasksLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_TasksLoopVerticalScrollRect == null )
     			{
		    		this.m_E_TasksLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/E_Tasks");
     			}
     			return this.m_E_TasksLoopVerticalScrollRect;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_BgImage = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.m_E_TasksLoopVerticalScrollRect = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_BgImage = null;
		private UnityEngine.UI.Button m_E_closeButton = null;
		private UnityEngine.UI.Image m_E_closeImage = null;
		private UnityEngine.UI.LoopVerticalScrollRect m_E_TasksLoopVerticalScrollRect = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgTaskViewComponent_AwakeSystem: AwakeSystem<DlgTaskViewComponent>
		{
		    protected override void Awake(DlgTaskViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgTaskViewComponent_DestroySystem: DestroySystem<DlgTaskViewComponent>
		{
		    protected override void Destroy(DlgTaskViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
