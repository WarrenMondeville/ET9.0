using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgServer : Entity, IUILogic
    {
        public DlgServerViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgServerViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.List.Configure("res://Assets/UI/Items/Item_serverTest.tscn", isHorizontal: true, minWidth: 220, minHeight: 96);
            this.View.List.AddItemRefreshListener(this.OnScrollItemRefreshHandler);
            this.View.EnterGameButton.AddListenerAsync(this.OnConfirmClickHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            ServerInfosComponent serverInfos = this.Root().GetComponent<ServerInfosComponent>();
            if (serverInfos.CurrentServerId == 0 && serverInfos.ServerInfoList.Count > 0)
            {
                serverInfos.CurrentServerId = (int)serverInfos.ServerInfoList[0].Id;
            }
            this.View.List.SetVisible(true, serverInfos.ServerInfoList.Count);
        }

        public void OnScrollItemRefreshHandler(Control item, int index)
        {
            ServerInfosComponent serverInfos = this.Root().GetComponent<ServerInfosComponent>();
            if (index < 0 || index >= serverInfos.ServerInfoList.Count)
            {
                return;
            }
            ServerInfo info = serverInfos.ServerInfoList[index];
            ColorRect bg = item.Find<ColorRect>("EI_serverTest");
            Label tip = item.Find<Label>("E_serverTestTip");
            BaseButton select = item.Find<BaseButton>("EButton_select");
            if (bg != null)
            {
                bg.Color = info.Id == serverInfos.CurrentServerId ? new Color(0.78f, 0.2f, 0.2f, 0.65f) : new Color(0.2f, 0.5f, 0.55f, 0.65f);
            }
            tip?.SetText(info.ServerName);
            select?.AddListener(() =>
            {
                serverInfos.CurrentServerId = (int)info.Id;
                this.View.Status?.SetText($"已选择: {info.ServerName}");
                this.View.List.RefillCells();
            });
        }

        public async ETTask OnConfirmClickHandler()
        {
            ServerInfosComponent serverInfos = this.Root().GetComponent<ServerInfosComponent>();
            if (serverInfos.CurrentServerId == 0)
            {
                this.View.Status?.SetText("请选择区服");
                return;
            }

            try
            {
                int errorCode = await LoginHelper.GetRoles(this.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"获取角色失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }
                UIComponent ui = this.Root().GetComponent<UIComponent>();
                await ui.ShowWindowAsync(WindowID.WindowID_Roles);
                ui.HideWindow(WindowID.WindowID_Server);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
