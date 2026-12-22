
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	public  partial class Scroll_Item_serverTest : Entity,IAwake,IDestroy,IUIScrollItem
	{
		private bool isCacheNode = false;
		public void SetCacheMode(bool isCache)
		{
			this.isCacheNode = isCache;
		}

		public Scroll_Item_serverTest BindTrans(Transform trans)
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

		public UnityEngine.UI.Button EButton_selectButton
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
     				if( this.m_EButton_selectButton == null )
     				{
		    			this.m_EButton_selectButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"EButton_select");
     				}
     				return this.m_EButton_selectButton;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"EButton_select");
     			}
     		}
     	}

		public UnityEngine.UI.Image EButton_selectImage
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
     				if( this.m_EButton_selectImage == null )
     				{
		    			this.m_EButton_selectImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EButton_select");
     				}
     				return this.m_EButton_selectImage;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"EButton_select");
     			}
     		}
     	}

		public UnityEngine.UI.Text E_serverTestTipText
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
     				if( this.m_E_serverTestTipText == null )
     				{
		    			this.m_E_serverTestTipText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"EButton_select/E_serverTestTip");
     				}
     				return this.m_E_serverTestTipText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"EButton_select/E_serverTestTip");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_EI_serverTestImage = null;
			this.m_EButton_selectButton = null;
			this.m_EButton_selectImage = null;
			this.m_E_serverTestTipText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_EI_serverTestImage = null;
		private UnityEngine.UI.Button m_EButton_selectButton = null;
		private UnityEngine.UI.Image m_EButton_selectImage = null;
		private UnityEngine.UI.Text m_E_serverTestTipText = null;
		public Transform uiTransform = null;

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class Scroll_Item_serverTest_DestroySystem: DestroySystem<Scroll_Item_serverTest>
		{
		    protected override void Destroy(Scroll_Item_serverTest self)
		    {
		        self.Destroy();
		    }
		}
	}
}
