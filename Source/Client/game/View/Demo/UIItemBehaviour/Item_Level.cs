
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class Scroll_Item_Level : Entity,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_Level BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public UnityEngine.UI.Image EI_serverTestImage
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
     				if( this.m_EI_serverTestImage == null )
     				{
		    			this.m_EI_serverTestImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EI_serverTest");
     				}
     				return this.m_EI_serverTestImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EI_serverTest");
     			}
     		}
     	}

		public UnityEngine.UI.Button E_EnterButton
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
     				if( this.m_E_EnterButton == null )
     				{
		    			this.m_E_EnterButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Enter");
     				}
     				return this.m_E_EnterButton;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Enter");
     			}
     		}
     	}

		public UnityEngine.UI.Image E_EnterImage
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
     				if( this.m_E_EnterImage == null )
     				{
		    			this.m_E_EnterImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Enter");
     				}
     				return this.m_E_EnterImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Enter");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_LevelStateText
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
     				if( this.m_E_LevelStateText == null )
     				{
		    			this.m_E_LevelStateText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Enter/E_LevelState");
     				}
     				return this.m_E_LevelStateText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Enter/E_LevelState");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_LevelNameText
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
     				if( this.m_E_LevelNameText == null )
     				{
		    			this.m_E_LevelNameText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_LevelName");
     				}
     				return this.m_E_LevelNameText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_LevelName");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_LevelDesText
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
     				if( this.m_E_LevelDesText == null )
     				{
		    			this.m_E_LevelDesText = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_LevelDes");
     				}
     				return this.m_E_LevelDesText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_LevelDes");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_EI_serverTestImage = null;
			this.m_E_EnterButton = null;
			this.m_E_EnterImage = null;
			this.m_E_LevelStateText = null;
			this.m_E_LevelNameText = null;
			this.m_E_LevelDesText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_EI_serverTestImage = null;
		private UnityEngine.UI.Button m_E_EnterButton = null;
		private UnityEngine.UI.Image m_E_EnterImage = null;
		private TMPro.TextMeshProUGUI m_E_LevelStateText = null;
		private TMPro.TextMeshProUGUI m_E_LevelNameText = null;
		private TMPro.TextMeshProUGUI m_E_LevelDesText = null;
		public Transform uiTransform = null;

		public void Destroy()
		{
			this.DestroyWidget();
		}

	}
}
