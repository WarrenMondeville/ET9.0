using System;
using ET.GodotClient;
using Godot;

namespace ET.Client
{
    public partial class DlgLoginViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public LineEdit AccountInput => this.root.Find<LineEdit>("E_Account");
        public LineEdit PasswordInput => this.root.Find<LineEdit>("E_Password");
        public BaseButton LoginButton => this.root.Find<BaseButton>("E_Login");
        public Label Status => this.root.Find<Label>("E_Status");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }

    public partial class DlgLogin : Entity, IUILogic
    {
        public DlgLoginViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgLoginViewComponent>();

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

        private async ETTask OnLoginClickHandler()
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

                UIComponent ui = this.Root().GetComponent<UIComponent>();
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

    public partial class DlgServerViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public UIList List => this.root.Find<UIList>("ELoopScrollList_server");
        public BaseButton EnterGameButton => this.root.Find<BaseButton>("E_EnterGame");
        public Label Status => this.root.Find<Label>("E_Status");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }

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

    public partial class DlgRolesViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public UIList RolesList => this.root.Find<UIList>("E_Roles");
        public LineEdit InputRoleName => this.root.Find<LineEdit>("E_InputRoleName");
        public BaseButton CreateRoleButton => this.root.Find<BaseButton>("E_CreateRole");
        public BaseButton DeletRoleButton => this.root.Find<BaseButton>("E_DeletRole");
        public BaseButton StartGameButton => this.root.Find<BaseButton>("E_StartGame");
        public Label Status => this.root.Find<Label>("E_Status");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }

    public partial class DlgRoles : Entity, IUILogic
    {
        public DlgRolesViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgRolesViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.RolesList.Configure("res://Assets/UI/Items/Item_role.tscn", isHorizontal: true, minWidth: 220, minHeight: 96);
            this.View.RolesList.AddItemRefreshListener(this.OnRoleListRefreshHandler);
            this.View.StartGameButton.AddListenerAsync(this.OnConfirmClickHandler);
            this.View.CreateRoleButton.AddListenerAsync(this.OnCreateRoleClickHandler);
            this.View.DeletRoleButton.AddListenerAsync(this.OnDeleteRoleClickHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.RefreshRoleItems();
        }

        public void RefreshRoleItems()
        {
            RoleInfosComponent roleInfos = this.Root().GetComponent<RoleInfosComponent>();
            if (roleInfos.CurrentRoleId == 0 && roleInfos.RoleInfos.Count > 0)
            {
                roleInfos.CurrentRoleId = roleInfos.RoleInfos[0].Entity.Id;
            }
            this.View.RolesList.SetVisible(true, roleInfos.RoleInfos.Count);
        }

        public void OnRoleListRefreshHandler(Control item, int index)
        {
            RoleInfosComponent roleInfos = this.Root().GetComponent<RoleInfosComponent>();
            if (index < 0 || index >= roleInfos.RoleInfos.Count)
            {
                return;
            }
            RoleInfo info = roleInfos.RoleInfos[index].Entity;
            ColorRect bg = item.Find<ColorRect>("E_roleBg");
            Label nameLabel = item.Find<Label>("E_rolename");
            BaseButton select = item.Find<BaseButton>("E_select");
            if (bg != null)
            {
                bg.Color = info.Id == roleInfos.CurrentRoleId ? new Color(0.2f, 0.65f, 0.3f, 1f) : new Color(0.35f, 0.35f, 0.35f, 1f);
            }
            nameLabel?.SetText(info.Name);
            select?.AddListener(() =>
            {
                roleInfos.CurrentRoleId = info.Id;
                this.View.Status?.SetText($"已选择角色: {info.Name}");
                this.View.RolesList.RefillCells();
            });
        }

        public async ETTask OnCreateRoleClickHandler()
        {
            string name = this.View.InputRoleName?.Text ?? "";
            if (string.IsNullOrWhiteSpace(name))
            {
                this.View.Status?.SetText("角色名为空");
                return;
            }
            try
            {
                int errorCode = await LoginHelper.CreateRole(this.Root(), name.Trim());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"创建角色失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.View.Status?.SetText("角色创建成功");
                this.RefreshRoleItems();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public async ETTask OnDeleteRoleClickHandler()
        {
            RoleInfosComponent roleInfos = this.Root().GetComponent<RoleInfosComponent>();
            if (roleInfos.CurrentRoleId == 0)
            {
                this.View.Status?.SetText("请选择要删除的角色");
                return;
            }
            try
            {
                int errorCode = await LoginHelper.DeleteRole(this.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"删除角色失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }
                roleInfos.CurrentRoleId = roleInfos.RoleInfos.Count > 0 ? roleInfos.RoleInfos[0].Entity.Id : 0;
                this.View.Status?.SetText("角色已删除");
                this.RefreshRoleItems();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public async ETTask OnConfirmClickHandler()
        {
            RoleInfosComponent roleInfos = this.Root().GetComponent<RoleInfosComponent>();
            if (roleInfos.CurrentRoleId == 0)
            {
                this.View.Status?.SetText("请选择角色");
                return;
            }
            try
            {
                this.View.Status?.SetText("正在进入游戏...");
                int errorCode = await LoginHelper.GetRealmKey(this.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"获取网关失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }

                errorCode = await LoginHelper.EnterGame(this.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    this.View.Status?.SetText($"进入游戏失败: {errorCode}");
                    Log.Error(errorCode.ToString());
                    return;
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    public partial class DlgLobbyViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton EnterMapButton => this.root.Find<BaseButton>("E_EnterMap");

        public void Awake()
        {
            this.root = this.GetParent<UIBaseWindow>().Root;
        }

        public void Destroy()
        {
            this.root = null;
        }
    }

    public partial class DlgLobby : Entity, IUILogic
    {
        public DlgLobbyViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgLobbyViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.EnterMapButton.AddListener(() => this.OnEnterMapClickHandler().NoContext());
        }

        public void ShowWindow(Entity contextData = null)
        {
        }

        public async ETTask OnEnterMapClickHandler()
        {
            await EnterMapHelper.EnterMapAsync(this.Root());
        }
    }

    [AUIEvent(WindowID.WindowID_Login)]
    public class DlgLoginEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgLoginViewComponent>(); uiBaseWindow.AddComponent<DlgLogin>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgLogin>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgLogin>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    [AUIEvent(WindowID.WindowID_Server)]
    public class DlgServerEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgServerViewComponent>(); uiBaseWindow.AddComponent<DlgServer>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgServer>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgServer>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    [AUIEvent(WindowID.WindowID_Roles)]
    public class DlgRolesEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgRolesViewComponent>(); uiBaseWindow.AddComponent<DlgRoles>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRoles>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgRoles>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    [AUIEvent(WindowID.WindowID_Lobby)]
    public class DlgLobbyEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.Normal; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgLobbyViewComponent>(); uiBaseWindow.AddComponent<DlgLobby>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgLobby>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgLobby>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
