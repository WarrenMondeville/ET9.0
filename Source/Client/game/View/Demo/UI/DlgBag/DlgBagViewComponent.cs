
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgBagViewComponent : Entity,IAwake,IDestroy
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

		public UnityEngine.UI.ToggleGroup E_TopButtonToggleGroup
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_TopButtonToggleGroup == null )
     			{
		    		this.m_E_TopButtonToggleGroup = UIFindHelper.FindDeepChild<UnityEngine.UI.ToggleGroup>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_TopButton");
     			}
     			return this.m_E_TopButtonToggleGroup;
     		}
     	}

		public UnityEngine.UI.Toggle E_WeaponToggle
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_WeaponToggle == null )
     			{
		    		this.m_E_WeaponToggle = UIFindHelper.FindDeepChild<UnityEngine.UI.Toggle>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_TopButton/E_Weapon");
     			}
     			return this.m_E_WeaponToggle;
     		}
     	}

		public UnityEngine.UI.Toggle E_ArmorToggle
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ArmorToggle == null )
     			{
		    		this.m_E_ArmorToggle = UIFindHelper.FindDeepChild<UnityEngine.UI.Toggle>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_TopButton/E_Armor");
     			}
     			return this.m_E_ArmorToggle;
     		}
     	}

		public UnityEngine.UI.Toggle E_RingToggle
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_RingToggle == null )
     			{
		    		this.m_E_RingToggle = UIFindHelper.FindDeepChild<UnityEngine.UI.Toggle>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_TopButton/E_Ring");
     			}
     			return this.m_E_RingToggle;
     		}
     	}

		public UnityEngine.UI.Toggle E_PropToggle
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_PropToggle == null )
     			{
		    		this.m_E_PropToggle = UIFindHelper.FindDeepChild<UnityEngine.UI.Toggle>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_TopButton/E_Prop");
     			}
     			return this.m_E_PropToggle;
     		}
     	}

		public UnityEngine.UI.LoopVerticalScrollRect E_BagItemsLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_BagItemsLoopVerticalScrollRect == null )
     			{
		    		this.m_E_BagItemsLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_BagItems");
     			}
     			return this.m_E_BagItemsLoopVerticalScrollRect;
     		}
     	}

		public UnityEngine.UI.Button E_PreviiousButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_PreviiousButton == null )
     			{
		    		this.m_E_PreviiousButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Previious");
     			}
     			return this.m_E_PreviiousButton;
     		}
     	}

		public UnityEngine.UI.Image E_PreviiousImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_PreviiousImage == null )
     			{
		    		this.m_E_PreviiousImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Previious");
     			}
     			return this.m_E_PreviiousImage;
     		}
     	}

		public UnityEngine.UI.Button E_NextButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_NextButton == null )
     			{
		    		this.m_E_NextButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Next");
     			}
     			return this.m_E_NextButton;
     		}
     	}

		public UnityEngine.UI.Image E_NextImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_NextImage == null )
     			{
		    		this.m_E_NextImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Next");
     			}
     			return this.m_E_NextImage;
     		}
     	}

		public UnityEngine.UI.Text E_PageText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_PageText == null )
     			{
		    		this.m_E_PageText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Page");
     			}
     			return this.m_E_PageText;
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
			this.m_E_TopButtonToggleGroup = null;
			this.m_E_WeaponToggle = null;
			this.m_E_ArmorToggle = null;
			this.m_E_RingToggle = null;
			this.m_E_PropToggle = null;
			this.m_E_BagItemsLoopVerticalScrollRect = null;
			this.m_E_PreviiousButton = null;
			this.m_E_PreviiousImage = null;
			this.m_E_NextButton = null;
			this.m_E_NextImage = null;
			this.m_E_PageText = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_BgImage = null;
		private UnityEngine.UI.ToggleGroup m_E_TopButtonToggleGroup = null;
		private UnityEngine.UI.Toggle m_E_WeaponToggle = null;
		private UnityEngine.UI.Toggle m_E_ArmorToggle = null;
		private UnityEngine.UI.Toggle m_E_RingToggle = null;
		private UnityEngine.UI.Toggle m_E_PropToggle = null;
		private UnityEngine.UI.LoopVerticalScrollRect m_E_BagItemsLoopVerticalScrollRect = null;
		private UnityEngine.UI.Button m_E_PreviiousButton = null;
		private UnityEngine.UI.Image m_E_PreviiousImage = null;
		private UnityEngine.UI.Button m_E_NextButton = null;
		private UnityEngine.UI.Image m_E_NextImage = null;
		private UnityEngine.UI.Text m_E_PageText = null;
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

		public class DlgBagViewComponent_AwakeSystem: AwakeSystem<DlgBagViewComponent>
		{
		    protected override void Awake(DlgBagViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgBagViewComponent_DestroySystem: DestroySystem<DlgBagViewComponent>
		{
		    protected override void Destroy(DlgBagViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
