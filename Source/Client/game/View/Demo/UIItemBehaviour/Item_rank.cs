
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class Scroll_Item_rank : Entity,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_rank BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public TMPro.TextMeshProUGUI E_RankOrderText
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
     				if( this.m_E_RankOrderText == null )
     				{
		    			this.m_E_RankOrderText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_RankOrder");
     				}
     				return this.m_E_RankOrderText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_RankOrder");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_NameText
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
     				if( this.m_E_NameText == null )
     				{
		    			this.m_E_NameText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Name");
     				}
     				return this.m_E_NameText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Name");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_LevelText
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
     				if( this.m_E_LevelText == null )
     				{
		    			this.m_E_LevelText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Level");
     				}
     				return this.m_E_LevelText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Level");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_RankOrderText = null;
			this.m_E_NameText = null;
			this.m_E_LevelText = null;
			this.uiTransform = null;
		}

		private TMPro.TextMeshProUGUI m_E_RankOrderText = null;
		private TMPro.TextMeshProUGUI m_E_NameText = null;
		private TMPro.TextMeshProUGUI m_E_LevelText = null;
		public Transform uiTransform = null;

		public void Destroy()
		{
			this.DestroyWidget();
		}

	}
}
