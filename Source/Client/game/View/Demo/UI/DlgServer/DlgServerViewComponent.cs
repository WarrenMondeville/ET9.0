
using UnityEngine;
using UnityEngine.UI;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgServerViewComponent : Entity,IAwake,IDestroy
	{
		public UnityEngine.UI.Button E_EnterGameButton
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_EnterGameButton == null )
     			{
		    		this.m_E_EnterGameButton = UIFindHelper.FindDeepChild<UnityEngine.UI.Button>(this.uiTransform.gameObject,"Sprite_BackGround/E_EnterGame");
     			}
     			return this.m_E_EnterGameButton;
     		}
     	}

		public UnityEngine.UI.Image E_EnterGameImage
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_E_EnterGameImage == null )
     			{
		    		this.m_E_EnterGameImage = UIFindHelper.FindDeepChild<UnityEngine.UI.Image>(this.uiTransform.gameObject,"Sprite_BackGround/E_EnterGame");
     			}
     			return this.m_E_EnterGameImage;
     		}
     	}

		public UnityEngine.UI.LoopHorizontalScrollRect ELoopScrollList_serverLoopHorizontalScrollRect
     	{
     		get
     		{
     			if (this.uiTransform == null)
     			{
     				Log.Error("uiTransform is null.");
     				return null;
     			}
     			if( this.m_ELoopScrollList_serverLoopHorizontalScrollRect == null )
     			{
		    		this.m_ELoopScrollList_serverLoopHorizontalScrollRect = UIFindHelper.FindDeepChild<UnityEngine.UI.LoopHorizontalScrollRect>(this.uiTransform.gameObject,"Sprite_BackGround/ELoopScrollList_server");
     			}
     			return this.m_ELoopScrollList_serverLoopHorizontalScrollRect;
     		}
     	}

		public void DestroyWidget()
		{
			this.m_E_EnterGameButton = null;
			this.m_E_EnterGameImage = null;
			this.m_ELoopScrollList_serverLoopHorizontalScrollRect = null;
			this.uiTransform = null;
		}

		private UnityEngine.UI.Button m_E_EnterGameButton = null;
		private UnityEngine.UI.Image m_E_EnterGameImage = null;
		private UnityEngine.UI.LoopHorizontalScrollRect m_ELoopScrollList_serverLoopHorizontalScrollRect = null;
		public Transform uiTransform = null;

		private void Awake()
		{
			this.uiTransform = this.GetParent<UIBaseWindow>().uiTransform;
		}

		private void Destroy()
		{
			this.DestroyWidget();
		}

		public class DlgServerViewComponent_AwakeSystem: AwakeSystem<DlgServerViewComponent>
		{
		    protected override void Awake(DlgServerViewComponent self)
		    {
		        self.Awake();
		    }
		}

		public class DlgServerViewComponent_DestroySystem: DestroySystem<DlgServerViewComponent>
		{
		    protected override void Destroy(DlgServerViewComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
