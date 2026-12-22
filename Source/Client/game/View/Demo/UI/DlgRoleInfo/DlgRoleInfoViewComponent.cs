
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgRoleInfoViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Text E_powerText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_powerText == null )
     			{
		    		this.m_E_powerText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/E_power");
     			}
     			return this.m_E_powerText;
     		}
     	}

		public UnityEngine.UI.Button E_UpLevelButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_UpLevelButton == null )
     			{
		    		this.m_E_UpLevelButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/E_UpLevel");
     			}
     			return this.m_E_UpLevelButton;
     		}
     	}

		public UnityEngine.UI.Image E_UpLevelImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_UpLevelImage == null )
     			{
		    		this.m_E_UpLevelImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/E_UpLevel");
     			}
     			return this.m_E_UpLevelImage;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Head
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_head == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Head");
		    	   this.m_es_equipitem_head = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_head;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Clothes
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_clothes == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Clothes");
		    	   this.m_es_equipitem_clothes = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_clothes;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Shoes
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_shoes == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Shoes");
		    	   this.m_es_equipitem_shoes = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_shoes;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Ring
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_ring == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Ring");
		    	   this.m_es_equipitem_ring = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_ring;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Weapon
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_weapon == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Weapon");
		    	   this.m_es_equipitem_weapon = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_weapon;
     		}
     	}

		public ES_EquipItem ES_EquipItem_Shield
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem_shield == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image/ES_EquipItem_Shield");
		    	   this.m_es_equipitem_shield = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem_shield;
     		}
     	}

		public UnityEngine.UI.Text E_attributePointText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_attributePointText == null )
     			{
		    		this.m_E_attributePointText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (1)/E_attributePoint");
     			}
     			return this.m_E_attributePointText;
     		}
     	}

		public ES_AttributeItem ES_AttributeItem
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_attributeitem == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (1)/ES_AttributeItem");
		    	   this.m_es_attributeitem = this.AddChild<ES_AttributeItem,Transform>(subTrans);
     			}
     			return this.m_es_attributeitem;
     		}
     	}

		public ES_AttributeItem ES_AttributeItem1
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_attributeitem1 == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (1)/ES_AttributeItem1");
		    	   this.m_es_attributeitem1 = this.AddChild<ES_AttributeItem,Transform>(subTrans);
     			}
     			return this.m_es_attributeitem1;
     		}
     	}

		public ES_AttributeItem ES_AttributeItem2
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_attributeitem2 == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (1)/ES_AttributeItem2");
		    	   this.m_es_attributeitem2 = this.AddChild<ES_AttributeItem,Transform>(subTrans);
     			}
     			return this.m_es_attributeitem2;
     		}
     	}

		public ES_AttributeItem ES_AttributeItem3
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_attributeitem3 == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (1)/ES_AttributeItem3");
		    	   this.m_es_attributeitem3 = this.AddChild<ES_AttributeItem,Transform>(subTrans);
     			}
     			return this.m_es_attributeitem3;
     		}
     	}

		public UnityEngine.UI.LoopVerticalScrollRect E_attrsLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_attrsLoopVerticalScrollRect == null )
     			{
		    		this.m_E_attrsLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"Sprite_BackGround/GameObject/Image (2)/E_attrs");
     			}
     			return this.m_E_attrsLoopVerticalScrollRect;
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
		    		this.m_E_closeButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/E_close");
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
		    		this.m_E_closeImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/E_close");
     			}
     			return this.m_E_closeImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_powerText = null;
			this.m_E_UpLevelButton = null;
			this.m_E_UpLevelImage = null;
			this.m_es_equipitem_head?.Dispose();
			this.m_es_equipitem_head = null;
			this.m_es_equipitem_clothes?.Dispose();
			this.m_es_equipitem_clothes = null;
			this.m_es_equipitem_shoes?.Dispose();
			this.m_es_equipitem_shoes = null;
			this.m_es_equipitem_ring?.Dispose();
			this.m_es_equipitem_ring = null;
			this.m_es_equipitem_weapon?.Dispose();
			this.m_es_equipitem_weapon = null;
			this.m_es_equipitem_shield?.Dispose();
			this.m_es_equipitem_shield = null;
			this.m_E_attributePointText = null;
			this.m_es_attributeitem?.Dispose();
			this.m_es_attributeitem = null;
			this.m_es_attributeitem1?.Dispose();
			this.m_es_attributeitem1 = null;
			this.m_es_attributeitem2?.Dispose();
			this.m_es_attributeitem2 = null;
			this.m_es_attributeitem3?.Dispose();
			this.m_es_attributeitem3 = null;
			this.m_E_attrsLoopVerticalScrollRect = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_powerText = null;
		private UnityEngine.UI.Button m_E_UpLevelButton = null;
		private UnityEngine.UI.Image m_E_UpLevelImage = null;
		private ES_EquipItem m_es_equipitem_head { get; set; }
		private ES_EquipItem m_es_equipitem_clothes { get; set; }
		private ES_EquipItem m_es_equipitem_shoes { get; set; }
		private ES_EquipItem m_es_equipitem_ring { get; set; }
		private ES_EquipItem m_es_equipitem_weapon { get; set; }
		private ES_EquipItem m_es_equipitem_shield  { get; set; }
		private UnityEngine.UI.Text m_E_attributePointText = null;
		private ES_AttributeItem m_es_attributeitem  { get; set; }
		private ES_AttributeItem m_es_attributeitem1  { get; set; }
		private ES_AttributeItem m_es_attributeitem2  { get; set; }
		private ES_AttributeItem m_es_attributeitem3  { get; set; }
		private UnityEngine.UI.LoopVerticalScrollRect m_E_attrsLoopVerticalScrollRect = null;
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

		public class DlgRoleInfoViewComponent_AwakeSystem: AwakeSystem<DlgRoleInfoViewComponent>
		{
		    protected override void Awake(DlgRoleInfoViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgRoleInfoViewComponent_DestroySystem: DestroySystem<DlgRoleInfoViewComponent>
		{
		    protected override void Destroy(DlgRoleInfoViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
