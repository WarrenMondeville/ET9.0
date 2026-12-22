
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ChildOf]
	public  partial class ES_EquipItem : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy
	{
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
		    		this.m_E_SelectImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Select");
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
		    		this.m_E_QualityButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Quality");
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
		    		this.m_E_QualityImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Quality");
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
		    		this.m_E_IconImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Icon");
     			}
     			return this.m_E_IconImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_SelectImage = null;
			this.m_E_QualityButton = null;
			this.m_E_QualityImage = null;
			this.m_E_IconImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_SelectImage = null;
		private UnityEngine.UI.Button m_E_QualityButton = null;
		private UnityEngine.UI.Image m_E_QualityImage = null;
		private UnityEngine.UI.Image m_E_IconImage = null;
		public Transform uiTransform = null;

		private void Awake(Transform transform)
		{
			this.uiTransform = transform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public void RegisterEventHandler(EquipPosition pos)
		{
		    this.E_QualityButton.AddListenerAsync(() => { return this.OnSelectedHandler(pos); });
		}

		public async ETTask OnSelectedHandler(EquipPosition pos)
		{
		    Item item = this.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
		    if (item == null)
		    {
		        return;
		    }
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_ItemProp);
		    DlgItemProp dlgItemProp = this.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>();
		    if (dlgItemProp == null)
		    {
		        Log.Error("DlgItemProp is null after ShowWindowAsync");
		        return;
		    }
		    await dlgItemProp.RefreshInfo(item,ItemContainerType.Equip);
		}

		public async ETTask RefreshShowItem(EquipPosition pos)
		{
		    Item item = this.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
		    if (item != null)
		    {
		        this.E_IconImage.overrideSprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
		        this.E_QualityImage.color = item.ItemQulityColor();
		    }
		    else
		    {
		        this.E_IconImage.sprite = null;
		        this.E_IconImage.overrideSprite = null;
		        this.E_QualityImage.color = Color.gray;
		    }
		}

		public async ETTask RefreshShowItem(int id)
		{
		    var item = ItemConfigCategory.Instance.Get(id);
		    if (item != null)
		    {
		        this.E_IconImage.overrideSprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Icon);
		    }
		    else
		    {
		        this.E_IconImage.sprite = null;
		        this.E_IconImage.overrideSprite = null;
		        this.E_QualityImage.color = Color.gray;
		    }
		}

		public class ES_EquipItem_UnityEngine_Transform_AwakeSystem: AwakeSystem<ES_EquipItem, UnityEngine.Transform>
		{
		    protected override void Awake(ES_EquipItem self, UnityEngine.Transform transform)
		    {
		        self.Awake(transform);
		    }
		}

		public class ES_EquipItem_DestroySystem: DestroySystem<ES_EquipItem>
		{
		    protected override void Destroy(ES_EquipItem self)
		    {
		        self.Destroy();
		    }
		}
	}
}
