
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	public  partial class Scroll_Item_role : Entity,IAwake,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_role BindTrans(Transform trans)
		{
			this.uiTransform = trans;
			return this;
		}

		public UnityEngine.UI.Image E_roleBgImage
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
     				if( this.m_E_roleBgImage == null )
     				{
		    			this.m_E_roleBgImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_roleBg");
     				}
     				return this.m_E_roleBgImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_roleBg");
     			}
     		}
     	}

		public UnityEngine.UI.Button E_selectButton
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
     				if( this.m_E_selectButton == null )
     				{
		    			this.m_E_selectButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_select");
     				}
     				return this.m_E_selectButton;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_select");
     			}
     		}
     	}

		public UnityEngine.UI.Image E_selectImage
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
     				if( this.m_E_selectImage == null )
     				{
		    			this.m_E_selectImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_select");
     				}
     				return this.m_E_selectImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_select");
     			}
     		}
     	}

		public UnityEngine.UI.Text E_rolenameText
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
     				if( this.m_E_rolenameText == null )
     				{
		    			this.m_E_rolenameText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_select/E_rolename");
     				}
     				return this.m_E_rolenameText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_select/E_rolename");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_roleBgImage = null;
			this.m_E_selectButton = null;
			this.m_E_selectImage = null;
			this.m_E_rolenameText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_roleBgImage = null;
		private UnityEngine.UI.Button m_E_selectButton = null;
		private UnityEngine.UI.Image m_E_selectImage = null;
		private UnityEngine.UI.Text m_E_rolenameText = null;
		public Transform uiTransform = null;

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class Scroll_Item_role_DestroySystem: DestroySystem<Scroll_Item_role>
		{
		    protected override void Destroy(Scroll_Item_role self)
		    {
		        self.Destroy();
		    }
		}
	}
}
