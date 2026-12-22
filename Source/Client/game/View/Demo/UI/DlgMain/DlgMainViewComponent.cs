
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgMainViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Text E_lvText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_lvText == null )
     			{
		    		this.m_E_lvText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"Sprite_BackGround/E_lv");
     			}
     			return this.m_E_lvText;
     		}
     	}

		public UnityEngine.UI.Text E_goldText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_goldText == null )
     			{
		    		this.m_E_goldText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"Sprite_BackGround/E_gold");
     			}
     			return this.m_E_goldText;
     		}
     	}

		public UnityEngine.UI.Text E_expText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_expText == null )
     			{
		    		this.m_E_expText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"Sprite_BackGround/E_exp");
     			}
     			return this.m_E_expText;
     		}
     	}

		public UnityEngine.UI.Button E_roleButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_roleButton == null )
     			{
		    		this.m_E_roleButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_role");
     			}
     			return this.m_E_roleButton;
     		}
     	}

		public UnityEngine.UI.Image E_roleImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_roleImage == null )
     			{
		    		this.m_E_roleImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_role");
     			}
     			return this.m_E_roleImage;
     		}
     	}

		public UnityEngine.UI.Button E_forgeButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_forgeButton == null )
     			{
		    		this.m_E_forgeButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_forge");
     			}
     			return this.m_E_forgeButton;
     		}
     	}

		public UnityEngine.UI.Image E_forgeImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_forgeImage == null )
     			{
		    		this.m_E_forgeImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_forge");
     			}
     			return this.m_E_forgeImage;
     		}
     	}

		public UnityEngine.UI.Button E_adventureButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_adventureButton == null )
     			{
		    		this.m_E_adventureButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_adventure");
     			}
     			return this.m_E_adventureButton;
     		}
     	}

		public UnityEngine.UI.Image E_adventureImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_adventureImage == null )
     			{
		    		this.m_E_adventureImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_adventure");
     			}
     			return this.m_E_adventureImage;
     		}
     	}

		public UnityEngine.UI.Button E_taskButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_taskButton == null )
     			{
		    		this.m_E_taskButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_task");
     			}
     			return this.m_E_taskButton;
     		}
     	}

		public UnityEngine.UI.Image E_taskImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_taskImage == null )
     			{
		    		this.m_E_taskImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_task");
     			}
     			return this.m_E_taskImage;
     		}
     	}

		public UnityEngine.UI.Button E_shopButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_shopButton == null )
     			{
		    		this.m_E_shopButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_shop");
     			}
     			return this.m_E_shopButton;
     		}
     	}

		public UnityEngine.UI.Image E_shopImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_shopImage == null )
     			{
		    		this.m_E_shopImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_shop");
     			}
     			return this.m_E_shopImage;
     		}
     	}

		public UnityEngine.UI.Button E_bagButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_bagButton == null )
     			{
		    		this.m_E_bagButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_bag");
     			}
     			return this.m_E_bagButton;
     		}
     	}

		public UnityEngine.UI.Image E_bagImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_bagImage == null )
     			{
		    		this.m_E_bagImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_bag");
     			}
     			return this.m_E_bagImage;
     		}
     	}

		public UnityEngine.UI.Button E_rankButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_rankButton == null )
     			{
		    		this.m_E_rankButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_rank");
     			}
     			return this.m_E_rankButton;
     		}
     	}

		public UnityEngine.UI.Image E_rankImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_rankImage == null )
     			{
		    		this.m_E_rankImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_rank");
     			}
     			return this.m_E_rankImage;
     		}
     	}

		public UnityEngine.UI.Button E_chatButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_chatButton == null )
     			{
		    		this.m_E_chatButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_chat");
     			}
     			return this.m_E_chatButton;
     		}
     	}

		public UnityEngine.UI.Image E_chatImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_chatImage == null )
     			{
		    		this.m_E_chatImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/Function/E_chat");
     			}
     			return this.m_E_chatImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_lvText = null;
			this.m_E_goldText = null;
			this.m_E_expText = null;
			this.m_E_roleButton = null;
			this.m_E_roleImage = null;
			this.m_E_forgeButton = null;
			this.m_E_forgeImage = null;
			this.m_E_adventureButton = null;
			this.m_E_adventureImage = null;
			this.m_E_taskButton = null;
			this.m_E_taskImage = null;
			this.m_E_shopButton = null;
			this.m_E_shopImage = null;
			this.m_E_bagButton = null;
			this.m_E_bagImage = null;
			this.m_E_rankButton = null;
			this.m_E_rankImage = null;
			this.m_E_chatButton = null;
			this.m_E_chatImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_lvText = null;
		private UnityEngine.UI.Text m_E_goldText = null;
		private UnityEngine.UI.Text m_E_expText = null;
		private UnityEngine.UI.Button m_E_roleButton = null;
		private UnityEngine.UI.Image m_E_roleImage = null;
		private UnityEngine.UI.Button m_E_forgeButton = null;
		private UnityEngine.UI.Image m_E_forgeImage = null;
		private UnityEngine.UI.Button m_E_adventureButton = null;
		private UnityEngine.UI.Image m_E_adventureImage = null;
		private UnityEngine.UI.Button m_E_taskButton = null;
		private UnityEngine.UI.Image m_E_taskImage = null;
		private UnityEngine.UI.Button m_E_shopButton = null;
		private UnityEngine.UI.Image m_E_shopImage = null;
		private UnityEngine.UI.Button m_E_bagButton = null;
		private UnityEngine.UI.Image m_E_bagImage = null;
		private UnityEngine.UI.Button m_E_rankButton = null;
		private UnityEngine.UI.Image m_E_rankImage = null;
		private UnityEngine.UI.Button m_E_chatButton = null;
		private UnityEngine.UI.Image m_E_chatImage = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgMainViewComponent_AwakeSystem: AwakeSystem<DlgMainViewComponent>
		{
		    protected override void Awake(DlgMainViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgMainViewComponent_DestroySystem: DestroySystem<DlgMainViewComponent>
		{
		    protected override void Destroy(DlgMainViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
