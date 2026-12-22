
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgAdventureViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Image E_BgImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_BgImage == null )
     			{
		    		this.m_E_BgImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg");
     			}
     			return this.m_E_BgImage;
     		}
     	}

		public UnityEngine.UI.LoopVerticalScrollRect E_LevelLoopVerticalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_LevelLoopVerticalScrollRect == null )
     			{
		    		this.m_E_LevelLoopVerticalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopVerticalScrollRect>(this.uiTransform.gameObject,"E_Bg/GameObject/Image/E_Level");
     			}
     			return this.m_E_LevelLoopVerticalScrollRect;
     		}
     	}

		public UnityEngine.UI.Button E_closeButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_closeButton == null )
     			{
		    		this.m_E_closeButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"E_Bg/E_close");
     			}
     			return this.m_E_closeButton;
     		}
     	}

		public UnityEngine.UI.Image E_closeImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_closeImage == null )
     			{
		    		this.m_E_closeImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"E_Bg/E_close");
     			}
     			return this.m_E_closeImage;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_BgImage = null;
			this.m_E_LevelLoopVerticalScrollRect = null;
			this.m_E_closeButton = null;
			this.m_E_closeImage = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Image m_E_BgImage = null;
		private UnityEngine.UI.LoopVerticalScrollRect m_E_LevelLoopVerticalScrollRect = null;
		private UnityEngine.UI.Button m_E_closeButton = null;
		private UnityEngine.UI.Image m_E_closeImage = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgAdventureViewComponent_AwakeSystem: AwakeSystem<DlgAdventureViewComponent>
		{
		    protected override void Awake(DlgAdventureViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgAdventureViewComponent_DestroySystem: DestroySystem<DlgAdventureViewComponent>
		{
		    protected override void Destroy(DlgAdventureViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
