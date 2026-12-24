
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class Scroll_Item_attr : Entity,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_attr BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public TMPro.TextMeshProUGUI E_attrdesText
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
     				if( this.m_E_attrdesText == null )
     				{
		    			this.m_E_attrdesText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_attrdes");
     				}
     				return this.m_E_attrdesText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_attrdes");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_attrdesText = null;
			this.uiTransform = null;
		}

		private TMPro.TextMeshProUGUI m_E_attrdesText = null;
		public Transform uiTransform = null;

		public void Destroy()
		{
			this.DestroyWidget();
		}

	}
}
