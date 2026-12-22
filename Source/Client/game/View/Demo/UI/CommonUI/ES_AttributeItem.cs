
using UnityEngine;
using UnityEngine.UI;
using System;
namespace ET.Client
{
	[EnableMethod]
	[ChildOf(typeof(DlgRoleInfoViewComponent))]
	public  partial class ES_AttributeItem : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy
	{
		public UnityEngine.UI.Text E_AttributeValueText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_AttributeValueText == null )
     			{
		    		this.m_E_AttributeValueText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_AttributeValue");
     			}
     			return this.m_E_AttributeValueText;
     		}
     	}

		public UnityEngine.UI.Button E_AddButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_AddButton == null )
     			{
		    		this.m_E_AddButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Add");
     			}
     			return this.m_E_AddButton;
     		}
     	}

		public UnityEngine.UI.Image E_AddImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_AddImage == null )
     			{
		    		this.m_E_AddImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Add");
     			}
     			return this.m_E_AddImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_AttributeValueText = null;
			this.m_E_AddButton = null;
			this.m_E_AddImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Text m_E_AttributeValueText = null;
		private UnityEngine.UI.Button m_E_AddButton = null;
		private UnityEngine.UI.Image m_E_AddImage = null;
		public Transform uiTransform = null;

		public void Refresh(string numbericValue)
		{
		    this.E_AttributeValueText.text = numbericValue;
		}

		public void RegisterEvent(int numbericType)
		{
		    this.E_AddButton.AddListenerAsync(() => { return this.RequestAddAttribute(numbericType); });
		}

		private async ETTask RequestAddAttribute(int numbericType)
		{
		    try
		    {
		        int errorCode = await NumericHelper.RequestAddAttributePoint(this.Root(),numbericType);
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            return;
		        }
		        Log.Debug("加点成功");
		        //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgRoleInfo>()?.Refresh();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }

		    await ETTask.CompletedTask;
		}

		private void Awake(Transform transform)
		{
			this.uiTransform = transform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class ES_AttributeItem_UnityEngine_Transform_AwakeSystem: AwakeSystem<ES_AttributeItem, UnityEngine.Transform>
		{
		    protected override void Awake(ES_AttributeItem self, UnityEngine.Transform transform)
		    {
		        self.Awake(transform);
		    }
		}

		public class ES_AttributeItem_DestroySystem: DestroySystem<ES_AttributeItem>
		{
		    protected override void Destroy(ES_AttributeItem self)
		    {
		        self.Destroy();
		    }
		}
	}
}
