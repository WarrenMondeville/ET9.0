using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgLogin :Entity,IAwake,IUILogic
	{
		
		public DlgLoginViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgLoginViewComponent>();} 

		 

		public void RegisterUIEvent()
		{
			this.View.E_LoginButton.AddListenerAsync(this.OnLoginClickHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		}

		private async ETTask OnLoginClickHandler()
		{
			try
			{
				int errorCode = await LoginHelper.Login(
					this.Root(),
					ConstValue.LoginAddress,
					this.View.E_AccountInputField.GetComponent<InputField>().text,
					this.View.E_PasswordInputField.GetComponent<InputField>().text);
				if (errorCode!= ErrorCode.ERR_Success)
				{
					Log.Error(errorCode.ToString());
					return;
				}

				errorCode = await LoginHelper.GetServerInfos(this.Root());
				if (errorCode!= ErrorCode.ERR_Success)
				{
					Log.Error(errorCode.ToString());
					return;
				}


				//显示登录之后的页面逻辑
				this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Login);
				await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Server);
			}
			catch (Exception e)
			{
				Log.Error(e.ToString());
			}
		}
	}
}
