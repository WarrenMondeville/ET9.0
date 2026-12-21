using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof(DlgServer))]
    [FriendOfAttribute(typeof(ET.Client.ServerInfosComponent))]
    public static class DlgServerSystem
    {
        public static void RegisterUIEvent(this DlgServer self)
        {
            self.View.E_EnterGameButton.AddListenerAsync(() => { return self.OnConfirmClickHandler(); });
            self.View.ELoopScrollList_serverLoopHorizontalScrollRect.AddItemRefreshListener((transform, index) =>
            {
                self.OnScrollItemRefreshHandler(transform, index);
            });
        }

        public static void ShowWindow(this DlgServer self, Entity contextData = null)
        {
            int count = self.Root().GetComponent<ServerInfosComponent>().ServerInfoList.Count;
            self.ScrollItemServerTests = self.AddUIScrollItems(self.ScrollItemServerTests, count);
            self.View.ELoopScrollList_serverLoopHorizontalScrollRect.SetVisible(true, count);
        }

        public static void HideWindow(this DlgServer self)
        {
            self.RemoveUIScrollItems(self.ScrollItemServerTests); self.ScrollItemServerTests = null;
        }


        public static void OnScrollItemRefreshHandler(this DlgServer self, Transform transform, int index)
        {
            Scroll_Item_serverTest serverTest = self.ScrollItemServerTests[index].BindTrans(transform);
            ServerInfo info = self.Root().GetComponent<ServerInfosComponent>().ServerInfoList[index];
            serverTest.EI_serverTestImage.color =
                    info.Id == self.Root().GetComponent<ServerInfosComponent>().CurrentServerId ? Color.red : Color.cyan;
            serverTest.E_serverTestTipText.SetText(info.ServerName);
            serverTest.EButton_selectButton.AddListener(() => { self.OnSelectServerItemHandler(info.Id); });
        }

        public static void OnSelectServerItemHandler(this DlgServer self, long serverId)
        {
            self.Root().GetComponent<ServerInfosComponent>().CurrentServerId = int.Parse(serverId.ToString());
            Log.Debug($"当前选择的服务器 Id 是:{serverId}");
            self.View.ELoopScrollList_serverLoopHorizontalScrollRect.RefillCells();
        }

        public static async ETTask OnConfirmClickHandler(this DlgServer self)
        {
            bool isSelect = self.Root().GetComponent<ServerInfosComponent>().CurrentServerId != 0;
            if (!isSelect)
            {
                Log.Error("请选择区服");
                return;
            }

            try
            {
                int errorCode = await LoginHelper.GetRoles(self.Root());
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                await self.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Roles);
                self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Server);
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }

            await ETTask.CompletedTask;
        }

    }
}
