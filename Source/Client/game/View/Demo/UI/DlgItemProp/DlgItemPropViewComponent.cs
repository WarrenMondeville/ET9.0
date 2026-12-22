
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgItemPropViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Button E_CloseMaskButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_CloseMaskButton == null )
     			{
		    		this.m_E_CloseMaskButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_CloseMask");
     			}
     			return this.m_E_CloseMaskButton;
     		}
     	}

		public UnityEngine.UI.Image E_CloseMaskImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_CloseMaskImage == null )
     			{
		    		this.m_E_CloseMaskImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_CloseMask");
     			}
     			return this.m_E_CloseMaskImage;
     		}
     	}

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

		public UnityEngine.UI.Image E_SelectImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_SelectImage == null )
     			{
		    		this.m_E_SelectImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/Item_bagItem/E_Select");
     			}
     			return this.m_E_SelectImage;
     		}
     	}

		public UnityEngine.UI.Button E_QualityButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_QualityButton == null )
     			{
		    		this.m_E_QualityButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/Item_bagItem/E_Quality");
     			}
     			return this.m_E_QualityButton;
     		}
     	}

		public UnityEngine.UI.Image E_QualityImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_QualityImage == null )
     			{
		    		this.m_E_QualityImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/Item_bagItem/E_Quality");
     			}
     			return this.m_E_QualityImage;
     		}
     	}

		public UnityEngine.UI.Image E_IconImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_IconImage == null )
     			{
		    		this.m_E_IconImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/Item_bagItem/E_Icon");
     			}
     			return this.m_E_IconImage;
     		}
     	}

		public UnityEngine.UI.Text E_NameText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_NameText == null )
     			{
		    		this.m_E_NameText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/E_Name");
     			}
     			return this.m_E_NameText;
     		}
     	}

		public UnityEngine.UI.Text E_DesText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_DesText == null )
     			{
		    		this.m_E_DesText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/GameObject/E_Des");
     			}
     			return this.m_E_DesText;
     		}
     	}

		public UnityEngine.UI.LoopVerticalScrollRect E_AttrsLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_AttrsLoopVerticalScrollRect == null )
     			{
		    		this.m_E_AttrsLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Attrs");
     			}
     			return this.m_E_AttrsLoopVerticalScrollRect;
     		}
     	}

		public UnityEngine.UI.Text E_ScoreText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ScoreText == null )
     			{
		    		this.m_E_ScoreText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Score");
     			}
     			return this.m_E_ScoreText;
     		}
     	}

		public UnityEngine.UI.Button E_EquipButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_EquipButton == null )
     			{
		    		this.m_E_EquipButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Equip");
     			}
     			return this.m_E_EquipButton;
     		}
     	}

		public UnityEngine.UI.Image E_EquipImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_EquipImage == null )
     			{
		    		this.m_E_EquipImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Equip");
     			}
     			return this.m_E_EquipImage;
     		}
     	}

		public UnityEngine.UI.Button E_UnEquipButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_UnEquipButton == null )
     			{
		    		this.m_E_UnEquipButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_UnEquip");
     			}
     			return this.m_E_UnEquipButton;
     		}
     	}

		public UnityEngine.UI.Image E_UnEquipImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_UnEquipImage == null )
     			{
		    		this.m_E_UnEquipImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_UnEquip");
     			}
     			return this.m_E_UnEquipImage;
     		}
     	}

		public UnityEngine.UI.Button E_SellButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_SellButton == null )
     			{
		    		this.m_E_SellButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Sell");
     			}
     			return this.m_E_SellButton;
     		}
     	}

		public UnityEngine.UI.Image E_SellImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_SellImage == null )
     			{
		    		this.m_E_SellImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Sell");
     			}
     			return this.m_E_SellImage;
     		}
     	}

		public UnityEngine.UI.Text E_PriceText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_PriceText == null )
     			{
		    		this.m_E_PriceText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Price");
     			}
     			return this.m_E_PriceText;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_CloseMaskButton = null;
			this.m_E_CloseMaskImage = null;
			this.m_E_BgImage = null;
			this.m_E_SelectImage = null;
			this.m_E_QualityButton = null;
			this.m_E_QualityImage = null;
			this.m_E_IconImage = null;
			this.m_E_NameText = null;
			this.m_E_DesText = null;
			this.m_E_AttrsLoopVerticalScrollRect = null;
			this.m_E_ScoreText = null;
			this.m_E_EquipButton = null;
			this.m_E_EquipImage = null;
			this.m_E_UnEquipButton = null;
			this.m_E_UnEquipImage = null;
			this.m_E_SellButton = null;
			this.m_E_SellImage = null;
			this.m_E_PriceText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Button m_E_CloseMaskButton = null;
		private UnityEngine.UI.Image m_E_CloseMaskImage = null;
		private UnityEngine.UI.Image m_E_BgImage = null;
		private UnityEngine.UI.Image m_E_SelectImage = null;
		private UnityEngine.UI.Button m_E_QualityButton = null;
		private UnityEngine.UI.Image m_E_QualityImage = null;
		private UnityEngine.UI.Image m_E_IconImage = null;
		private UnityEngine.UI.Text m_E_NameText = null;
		private UnityEngine.UI.Text m_E_DesText = null;
		private UnityEngine.UI.LoopVerticalScrollRect m_E_AttrsLoopVerticalScrollRect = null;
		private UnityEngine.UI.Text m_E_ScoreText = null;
		private UnityEngine.UI.Button m_E_EquipButton = null;
		private UnityEngine.UI.Image m_E_EquipImage = null;
		private UnityEngine.UI.Button m_E_UnEquipButton = null;
		private UnityEngine.UI.Image m_E_UnEquipImage = null;
		private UnityEngine.UI.Button m_E_SellButton = null;
		private UnityEngine.UI.Image m_E_SellImage = null;
		private UnityEngine.UI.Text m_E_PriceText = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgItemPropViewComponent_AwakeSystem: AwakeSystem<DlgItemPropViewComponent>
		{
		    protected override void Awake(DlgItemPropViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgItemPropViewComponent_DestroySystem: DestroySystem<DlgItemPropViewComponent>
		{
		    protected override void Destroy(DlgItemPropViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
