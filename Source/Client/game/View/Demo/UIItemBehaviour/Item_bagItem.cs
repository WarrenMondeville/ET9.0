
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	public  partial class Scroll_Item_bagItem : Entity,IAwake,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_bagItem BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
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
     			if (this.isCacheNode)
     			{
     				if( this.m_E_SelectImage == null )
     				{
		    			this.m_E_SelectImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Select");
     				}
     				return this.m_E_SelectImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Select");
     			}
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
     			if (this.isCacheNode)
     			{
     				if( this.m_E_QualityButton == null )
     				{
		    			this.m_E_QualityButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Quality");
     				}
     				return this.m_E_QualityButton;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Quality");
     			}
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
     			if (this.isCacheNode)
     			{
     				if( this.m_E_QualityImage == null )
     				{
		    			this.m_E_QualityImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Quality");
     				}
     				return this.m_E_QualityImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Quality");
     			}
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
     			if (this.isCacheNode)
     			{
     				if( this.m_E_IconImage == null )
     				{
		    			this.m_E_IconImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Icon");
     				}
     				return this.m_E_IconImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Icon");
     			}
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

		public async ETTask Refresh(long id)
		{
		    Item item = this.Root().GetComponent<BagComponent>().GetItemById(id);
		    if (item == null)
		    {
		        Log.Warning($"bag item not found: {id}");
		        return;
		    }
		    this.E_QualityButton.AddListenerAsync(() => { return this.OnShowItemEntryPopUpHandler(id); });
		    var sprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
		    if (this.IsDisposed || this.uiTransform == null)
		    {
		        return;
		    }
		    this.E_IconImage.overrideSprite = sprite;
		    this.E_QualityImage.color = item.ItemQulityColor();
		}

		public async ETTask OnShowItemEntryPopUpHandler(long id)
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_ItemProp);
		    Item item = this.Root().GetComponent<BagComponent>().GetItemById(id);
		    if (item == null)
		    {
		        Log.Warning($"bag item not found: {id}");
		        return;
		    }
		    DlgItemProp dlgItemProp = this.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>();
		    if (dlgItemProp == null)
		    {
		        Log.Error("DlgItemProp is null after ShowWindowAsync");
		        return;
		    }
		    await dlgItemProp.RefreshInfo(item,ItemContainerType.Bag);
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class Scroll_Item_bagItem_DestroySystem: DestroySystem<Scroll_Item_bagItem>
		{
		    protected override void Destroy(Scroll_Item_bagItem self)
		    {
		        self.Destroy();
		    }
		}
	}
}
