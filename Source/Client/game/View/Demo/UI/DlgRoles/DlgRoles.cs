using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(RoleInfo))]
	[FriendOf(typeof(RoleInfosComponent))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgRoles :Entity,IAwake,IUILogic
	{

		public DlgRolesViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRolesViewComponent>();}
		public Dictionary<int, Scroll_Item_role> ScrollItemRoles { get; set; } = new();

		public void RegisterUIEvent()
		{
		    this.View.E_StartGameButton.AddListenerAsync(() => { return this.OnConfirmClickHandler(); });
		    this.View.E_CreateRoleButton.AddListenerAsync(() => { return this.OnCreateRoleClickHandler(); });
		    this.View.E_DeletRoleButton.AddListenerAsync(() => { return this.OnDeleteRoleClickHandler(); });
		    this.View.E_RolesLoopHorizontalScrollRect.AddItemRefreshListener(((transform, i) => { this.OnRoleListRefreshHandler(transform, i); }));
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.RefreshRoleItems();
		}

		public void RefreshRoleItems()
		{
		    int count = this.Root().GetComponent<RoleInfosComponent>().RoleInfos.Count;
		    this.ScrollItemRoles = this.AddUIScrollItems(this.ScrollItemRoles, count);
		    this.View.E_RolesLoopHorizontalScrollRect.SetVisible(true, count);
		}

		public void OnRoleListRefreshHandler(Transform transform, int index)
		{
		    Scroll_Item_role scrollItemRole = this.ScrollItemRoles[index].BindTrans(transform);
		    RoleInfo info = this.Root().GetComponent<RoleInfosComponent>().RoleInfos[index].Entity;
		    var curId = this.Root().GetComponent<RoleInfosComponent>().CurrentRoleId;
		    //Log.Error($"index {index} infoId{info.Id}  curId {curId}");
		    scrollItemRole.E_roleBgImage.color = info.Id == curId? Color.green : Color.gray;
		    scrollItemRole.E_rolenameText.SetText(info.Name);
		    scrollItemRole.E_selectButton.AddListener(() => { this.OnRoleItemClickHandler(info.Id); });
		}

		public void OnRoleItemClickHandler(long roleId)
		{
		    this.Root().GetComponent<RoleInfosComponent>().CurrentRoleId = roleId;
		    this.View.E_RolesLoopHorizontalScrollRect.RefillCells();
		}

		public async ETTask OnCreateRoleClickHandler()
		{
		    string name = this.View.E_InputRoleNameInputField.text;
		    if (string.IsNullOrEmpty(name))
		    {
		        Log.Error("角色名为空");
		        return;
		    }

		    try
		    {
		        int errorCode = await LoginHelper.CreateRole(this.Root(), name);
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }

		        this.RefreshRoleItems();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }
		}

		public async ETTask OnDeleteRoleClickHandler()
		{
		    if (this.Root().GetComponent<RoleInfosComponent>().CurrentRoleId == 0)
		    {
		        Log.Error("请选择要删除的角色");
		        return;
		    }

		    try
		    {
		        int errorCode = await LoginHelper.DeleteRole(this.Root());
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }

		        this.RefreshRoleItems();
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }
		}

		public async ETTask OnConfirmClickHandler()
		{
		    if (this.Root().GetComponent<RoleInfosComponent>().CurrentRoleId == 0)
		    {
		        Log.Error("请选择角色");
		        return;
		    }

		    try
		    {
		        int errorCode = await LoginHelper.GetRealmKey(this.Root());
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }

		        errorCode = await LoginHelper.EnterGame(this.Root());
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
