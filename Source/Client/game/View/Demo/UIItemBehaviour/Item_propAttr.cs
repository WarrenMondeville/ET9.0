
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	public  partial class Scroll_Item_propAttr : Entity,IAwake,IDestroy,IUIScrollItem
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

		public UnityEngine.UI.Text E_DesText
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
		    			this.m_E_DesText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Des");
     				}
     				return this.m_E_DesText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_Des");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_DesText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_DesText = null;
		public Transform uiTransform = null;

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class Scroll_Item_propAttr_DestroySystem: DestroySystem<Scroll_Item_propAttr>
		{
		    protected override void Destroy(Scroll_Item_propAttr self)
		    {
		        self.Destroy();
		    }
		}
	}
}
