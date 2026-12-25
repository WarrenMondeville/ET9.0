using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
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
}
