using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof (DlgRoles))]
    [FriendOf(typeof (RoleInfosComponent))]
    [FriendOf(typeof (RoleInfo))]
    public static class DlgRolesSystem
    {
        public static void RegisterUIEvent(this DlgRoles self)
        {
            self.View.E_StartGameButton.AddListenerAsync(() => { return self.OnConfirmClickHandler(); });
            self.View.E_CreateRoleButton.AddListenerAsync(() => { return self.OnCreateRoleClickHandler(); });
            self.View.E_DeletRoleButton.AddListenerAsync(() => { return self.OnDeleteRoleClickHandler(); });
            self.View.E_RolesLoopHorizontalScrollRect.AddItemRefreshListener(((transform, i) => { self.OnRoleListRefreshHandler(transform, i); }));
        }

        public static void ShowWindow(this DlgRoles self, Entity contextData = null)
        {
            self.RefreshRoleItems();
        }

        public static void RefreshRoleItems(this DlgRoles self)
        {
            int count = self.Root().GetComponent<RoleInfosComponent>().RoleInfos.Count;
            self.ScrollItemRoles = self.AddUIScrollItems(self.ScrollItemRoles, count);
            self.View.E_RolesLoopHorizontalScrollRect.SetVisible(true, count);
        }

        public static void OnRoleListRefreshHandler(this DlgRoles self, Transform transform, int index)
        {
            Scroll_Item_role scrollItemRole = self.ScrollItemRoles[index].BindTrans(transform);
            RoleInfo info = self.Root().GetComponent<RoleInfosComponent>().RoleInfos[index].Entity;
            var curId = self.Root().GetComponent<RoleInfosComponent>().CurrentRoleId;
            //Log.Error($"index {index} infoId{info.Id}  curId {curId}");
            scrollItemRole.E_roleBgImage.color = info.Id == curId? Color.green : Color.gray;
            scrollItemRole.E_rolenameText.SetText(info.Name);
            scrollItemRole.E_selectButton.AddListener(() => { self.OnRoleItemClickHandler(info.Id); });
        }

        public static void OnRoleItemClickHandler(this DlgRoles self, long roleId)
        {
            self.Root().GetComponent<RoleInfosComponent>().CurrentRoleId = roleId;
            self.View.E_RolesLoopHorizontalScrollRect.RefillCells();
        }

        public static async ETTask OnCreateRoleClickHandler(this DlgRoles self)
        {
            string name = self.View.E_InputRoleNameInputField.text;
            if (string.IsNullOrEmpty(name))
            {
                Log.Error("角色名为空");
                return;
            }

            try
            {
                int errorCode = await LoginHelper.CreateRole(self.Root(), name);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.RefreshRoleItems();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        public static async ETTask OnDeleteRoleClickHandler(this DlgRoles self)
        {
            if (self.Root().GetComponent<RoleInfosComponent>().CurrentRoleId == 0)
            {
                Log.Error("请选择要删除的角色");
                return;
            }

            try
            {
                int errorCode = await LoginHelper.DeleteRole(self.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.RefreshRoleItems();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        public static async ETTask OnConfirmClickHandler(this DlgRoles self)
        {
            if (self.Root().GetComponent<RoleInfosComponent>().CurrentRoleId == 0)
            {
                Log.Error("请选择角色");
                return;
            }

            try
            {
                int errorCode = await LoginHelper.GetRealmKey(self.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                errorCode = await LoginHelper.EnterGame(self.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                
                
                //self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Roles);
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
            
            await ETTask.CompletedTask;
        }
    }
}
