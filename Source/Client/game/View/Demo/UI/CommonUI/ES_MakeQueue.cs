
using UnityEngine;
using UnityEngine.UI;
using System;
namespace ET.Client
{
	[FriendOf(typeof(Production))]
	[EnableMethod]
	[ChildOf(typeof(DlgForgeViewComponent))]
	public  partial class ES_MakeQueue : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy
	{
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

		public UnityEngine.UI.Slider E_MakeTimeSlider
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_MakeTimeSlider == null )
     			{
		    		this.m_E_MakeTimeSlider = UIFindHelper.FindDeepChild<UnityEngine.UI.Slider>(this.uiTransform.gameObject,"E_MakeTime");
     			}
     			return this.m_E_MakeTimeSlider;
     		}
     	}

		public UnityEngine.UI.Text E_LeftTimeText
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_LeftTimeText == null )
     			{
		    		this.m_E_LeftTimeText = UIFindHelper.FindDeepChild<UnityEngine.UI.Text>(this.uiTransform.gameObject,"E_LeftTime");
     			}
     			return this.m_E_LeftTimeText;
     		}
     	}

		public UnityEngine.UI.Button E_ReciveButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ReciveButton == null )
     			{
		    		this.m_E_ReciveButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Recive");
     			}
     			return this.m_E_ReciveButton;
     		}
     	}

		public UnityEngine.UI.Image E_ReciveImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_ReciveImage == null )
     			{
		    		this.m_E_ReciveImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Recive");
     			}
     			return this.m_E_ReciveImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_es_equipitem?.Dispose();
			this.m_es_equipitem = null;
			this.m_E_MakeTimeSlider = null;
			this.m_E_LeftTimeText = null;
			this.m_E_ReciveButton = null;
			this.m_E_ReciveImage = null;
			this.uiTransform = null;
		}

		private ES_EquipItem m_es_equipitem { get; set; }
		private UnityEngine.UI.Slider m_E_MakeTimeSlider = null;
		private UnityEngine.UI.Text m_E_LeftTimeText = null;
		private UnityEngine.UI.Button m_E_ReciveButton = null;
		private UnityEngine.UI.Image m_E_ReciveImage = null;
		public Transform uiTransform = null;

		public async ETTask Refresh(Production production)
		{
		    if (production == null || !production.IsMakingState())
		    {
		        this.uiTransform.SetVisible(false);
		        return;
		    }

		    this.uiTransform.SetVisible(true);
		    int itemConfigId = ForgeProductionConfigCategory.Instance.Get(production.ConfigId).ItemConfigId;
		    await this.ES_EquipItem.RefreshShowItem(itemConfigId);
		    if (this.IsDisposed)
		    {
		        return;
		    }

		    bool isCanRecive = production.IsMakingTimeOver() && production.IsMakingState();

		    this.E_LeftTimeText.SetText(production.GetRemainTimeStr());
		    this.E_MakeTimeSlider.value = production.GetRemainTimeValue();

		    this.E_MakeTimeSlider.SetVisible(!isCanRecive);
		    this.E_LeftTimeText.SetVisible(!isCanRecive);
		    this.E_ReciveButton.SetVisible(isCanRecive);
		    this.E_ReciveButton.AddListenerAsync(() => { return this.OnReciveButtonHandler(production.Id); });
		}

		public async ETTask OnReciveButtonHandler(long productionId)
		{
		    try
		    {
		        int errorCode = await ForgeHelper.RecievedProductionItem(this.Root(), productionId);
		        if (errorCode!= ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }
		        //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgForge>().RefreshMakeQueue();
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

		public class ES_MakeQueue_UnityEngine_Transform_AwakeSystem: AwakeSystem<ES_MakeQueue, UnityEngine.Transform>
		{
		    protected override void Awake(ES_MakeQueue self, UnityEngine.Transform transform)
		    {
		        self.Awake(transform);
		    }
		}

		public class ES_MakeQueue_DestroySystem: DestroySystem<ES_MakeQueue>
		{
		    protected override void Destroy(ES_MakeQueue self)
		    {
		        self.Destroy();
		    }
		}
	}
}
