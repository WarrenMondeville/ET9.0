using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgLogin : Entity, IUILogic
    {
        public DlgLoginViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgLoginViewNode>();

        public void RegisterUIEvent()
        {
            this.View.LoginButton.AddListenerAsync(this.OnLoginClickHandler);
            if (this.View.AccountInput != null && string.IsNullOrEmpty(this.View.AccountInput.Text))
            {
                this.View.AccountInput.Text = "godotsmoke";
            }
            if (this.View.PasswordInput != null && string.IsNullOrEmpty(this.View.PasswordInput.Text))
            {
                this.View.PasswordInput.Text = "123456";
            }
        }

        public void ShowWindow(Entity contextData = null)
        {
        }

        private async UniTask OnLoginClickHandler()
        {
            try
            {
                this.View.Status?.SetText("登录中...");
                string account = this.View.AccountInput?.Text ?? "";
                string password = this.View.PasswordInput?.Text ?? "";
                int errorCode = await LoginHelper.Login(this.Root(), GodotBootConfig.LoginAddress, account, password);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"登录失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }

                errorCode = await LoginHelper.GetServerInfos(this.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"获取区服失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }

                UINode ui = this.Root().GetNode<UINode>();
                ui.HideWindow(WindowID.WindowID_Login);
                await ui.ShowWindowAsync(WindowID.WindowID_Server);
            }
            catch (Exception e)
            {
                this.View.Status?.SetText("登录异常，请查看日志");
                Log.Error(e);
            }
        }
    }
}
