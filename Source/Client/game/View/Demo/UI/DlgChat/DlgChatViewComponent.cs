
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgChatViewComponent : Entity,IAwake,IDestroy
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

		public UnityEngine.UI.LoopVerticalScrollRect E_ChatLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ChatLoopVerticalScrollRect == null )
     			{
		    		this.m_E_ChatLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/GameObject/E_Chat");
     			}
     			return this.m_E_ChatLoopVerticalScrollRect;
     		}
     	}

		public UnityEngine.UI.InputField E_MsgInputField
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_MsgInputField == null )
     			{
		    		this.m_E_MsgInputField = UIFindHelper.FindDeepChild<UnityEngine.UI.InputField>(this.uiTransform.gameObject,"E_Bg/GameObject/E_Msg");
     			}
     			return this.m_E_MsgInputField;
     		}
     	}

		public UnityEngine.UI.Image E_MsgImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_MsgImage == null )
     			{
		    		this.m_E_MsgImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/E_Msg");
     			}
     			return this.m_E_MsgImage;
     		}
     	}

		public UnityEngine.UI.Button E_SendButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_SendButton == null )
     			{
		    		this.m_E_SendButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/E_Send");
     			}
     			return this.m_E_SendButton;
     		}
     	}

		public UnityEngine.UI.Image E_SendImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_SendImage == null )
     			{
		    		this.m_E_SendImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/E_Send");
     			}
     			return this.m_E_SendImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_BgImage = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.m_E_ChatLoopVerticalScrollRect = null;
			this.m_E_MsgInputField = null;
			this.m_E_MsgImage = null;
			this.m_E_SendButton = null;
			this.m_E_SendImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_BgImage = null;
		private UnityEngine.UI.Button m_E_closeButton = null;
		private UnityEngine.UI.Image m_E_closeImage = null;
		private UnityEngine.UI.LoopVerticalScrollRect m_E_ChatLoopVerticalScrollRect = null;
		private UnityEngine.UI.InputField m_E_MsgInputField = null;
		private UnityEngine.UI.Image m_E_MsgImage = null;
		private UnityEngine.UI.Button m_E_SendButton = null;
		private UnityEngine.UI.Image m_E_SendImage = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgChatViewComponent_AwakeSystem: AwakeSystem<DlgChatViewComponent>
		{
		    protected override void Awake(DlgChatViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgChatViewComponent_DestroySystem: DestroySystem<DlgChatViewComponent>
		{
		    protected override void Destroy(DlgChatViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
