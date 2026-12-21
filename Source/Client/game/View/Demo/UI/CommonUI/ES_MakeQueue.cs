
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ChildOf(typeof(DlgForgeViewComponent))]
	public  class ES_MakeQueue : Entity,ET.IAwake<UnityEngine.Transform>,IDestroy 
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
	}
}
