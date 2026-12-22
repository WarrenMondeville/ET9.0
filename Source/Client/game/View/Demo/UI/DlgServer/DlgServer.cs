using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(ServerInfosComponent))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgServer :Entity,IAwake,IUILogic
	{

		public DlgServerViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgServerViewComponent>();} 

		public Dictionary<int, Scroll_Item_serverTest> ScrollItemServerTests { get; set; } = new();

		public void RegisterUIEvent()
		{
		    this.View.E_EnterGameButton.AddListenerAsync(() => { return this.OnConfirmClickHandler(); });
		    this.View.ELoopScrollList_serverLoopHorizontalScrollRect.AddItemRefreshListener((transform, index) =>
		    {
		        this.OnScrollItemRefreshHandler(transform, index);
		    });
		}

		public void ShowWindow(Entity contextData = null)
		{
		    int count = this.Root().GetComponent<ServerInfosComponent>().ServerInfoList.Count;
		    this.ScrollItemServerTests = this.AddUIScrollItems(this.ScrollItemServerTests, count);
		    this.View.ELoopScrollList_serverLoopHorizontalScrollRect.SetVisible(true, count);
		}

		public void HideWindow()
		{
		    this.RemoveUIScrollItems(this.ScrollItemServerTests); this.ScrollItemServerTests = null;
		}

		public void OnScrollItemRefreshHandler(Transform transform, int index)
		{
		    Scroll_Item_serverTest serverTest = this.ScrollItemServerTests[index].BindTrans(transform);
		    ServerInfo info = this.Root().GetComponent<ServerInfosComponent>().ServerInfoList[index];
		    serverTest.EI_serverTestImage.color =
		            info.Id == this.Root().GetComponent<ServerInfosComponent>().CurrentServerId ? Color.red : Color.cyan;
		    serverTest.E_serverTestTipText.SetText(info.ServerName);
		    serverTest.EButton_selectButton.AddListener(() => { this.OnSelectServerItemHandler(info.Id); });
		}

		public void OnSelectServerItemHandler(long serverId)
		{
		    this.Root().GetComponent<ServerInfosComponent>().CurrentServerId = int.Parse(serverId.ToString());
		    Log.Debug($"当前选择的服务器 Id 是:{serverId}");
		    this.View.ELoopScrollList_serverLoopHorizontalScrollRect.RefillCells();
		}

		public async ETTask OnConfirmClickHandler()
		{
		    bool isSelect = this.Root().GetComponent<ServerInfosComponent>().CurrentServerId != 0;
		    if (!isSelect)
		    {
		        Log.Error("请选择区服");
		        return;
		    }

		    try
		    {
		        int errorCode = await LoginHelper.GetRoles(this.Root());
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }
		        await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Roles);
		        this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Server);
		    }
		    catch (Exception e)
		    {
		        Log.Error(e.ToString());
		    }

		    await ETTask.CompletedTask;
		}
	}
}
