
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	public  partial class Scroll_Item_Production : Entity,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_Production BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public ES_EquipItem ES_EquipItem
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_es_equipitem == null )
     			{
		    	   Transform subTrans = UIFindHelper.FindDeepChild<Transform>(this.uiTransform.gameObject,"ES_EquipItem");
		    	   this.m_es_equipitem = this.AddChild<ES_EquipItem,Transform>(subTrans);
     			}
     			return this.m_es_equipitem;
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

		public TMPro.TextMeshProUGUI E_Mat1Text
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
     				if( this.m_E_Mat1Text == null )
     				{
		    			this.m_E_Mat1Text = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Mat1");
     				}
     				return this.m_E_Mat1Text;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Mat1");
     			}
     		}
     	}

		public TMPro.TextMeshProUGUI E_Mat2Text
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
     				if( this.m_E_Mat2Text == null )
     				{
		    			this.m_E_Mat2Text = UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Mat2");
     				}
     				return this.m_E_Mat2Text;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<TMPro.TextMeshProUGUI>(this.uiTransform.gameObject,"E_Mat2");
     			}
     		}
     	}

		public UnityEngine.UI.Button E_MakeButton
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
     				if( this.m_E_MakeButton == null )
     				{
		    			this.m_E_MakeButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Make");
     				}
     				return this.m_E_MakeButton;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Make");
     			}
     		}
     	}

		public UnityEngine.UI.Image E_MakeImage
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
     				if( this.m_E_MakeImage == null )
     				{
		    			this.m_E_MakeImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Make");
     				}
     				return this.m_E_MakeImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Make");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_es_equipitem?.Dispose();
			this.m_es_equipitem = null;
			this.m_E_NameText = null;
			this.m_E_Mat1Text = null;
			this.m_E_Mat2Text = null;
			this.m_E_MakeButton = null;
			this.m_E_MakeImage = null;
			this.uiTransform = null;
		}

		private ES_EquipItem m_es_equipitem { get; set; }
		private TMPro.TextMeshProUGUI m_E_NameText = null;
		private TMPro.TextMeshProUGUI m_E_Mat1Text = null;
		private TMPro.TextMeshProUGUI m_E_Mat2Text = null;
		private UnityEngine.UI.Button m_E_MakeButton = null;
		private UnityEngine.UI.Image m_E_MakeImage = null;
		public Transform uiTransform = null;

		public void Destroy()
		{
			this.DestroyWidget();
		}

	}
}
