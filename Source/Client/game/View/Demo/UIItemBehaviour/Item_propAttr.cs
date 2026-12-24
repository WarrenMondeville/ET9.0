
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class Scroll_Item_propAttr : Entity,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_propAttr BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public TMPro.TextMeshProUGUI E_DesText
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
     				if( this.m_E_DesText == null )
     				{
		    			this.m_E_DesText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Des");
     				}
     				return this.m_E_DesText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Des");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_DesText = null;
			this.uiTransform = null;
		}

		private TMPro.TextMeshProUGUI m_E_DesText = null;
		public Transform uiTransform = null;

		public void Destroy()
		{
			this.DestroyWidget();
		}

	}
}
