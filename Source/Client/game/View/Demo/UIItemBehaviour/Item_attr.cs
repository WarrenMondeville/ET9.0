
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	public  partial class Scroll_Item_attr : Entity,IAwake,IDestroy,IUIScrollItem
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

		public UnityEngine.UI.Text E_attrdesText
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
		    			this.m_E_attrdesText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_attrdes");
     				}
     				return this.m_E_attrdesText;
     			}
     			else
     			{
		    		return UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_attrdes");
     			}
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_attrdesText = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_attrdesText = null;
		public Transform uiTransform = null;

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class Scroll_Item_attr_DestroySystem: DestroySystem<Scroll_Item_attr>
		{
		    protected override void Destroy(Scroll_Item_attr self)
		    {
		        self.Destroy();
		    }
		}
	}
}
