using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof(DlgChat))]
    [FriendOf(typeof(ChatInfo))]
    public static class DlgChatSystem
    {
        public static void RegisterUIEvent(this DlgChat self)
        {
            self.RegisterCloseEvent<DlgChat>(self.View.E_closeButton);
            self.View.E_SendButton.AddListenerAsync(self.OnSendMessageClickHandler);
            self.View.E_ChatLoopVerticalScrollRect.AddItemRefreshListener(self.OnChatItemLoopHandler);
        }

        public static void ShowWindow(this DlgChat self, Entity contextData = null)
        {
            self.Refresh();
        }

        public static void OnHideWindow(this DlgChat self)
        {
            self.RemoveUIScrollItems(self.ScrollItemChats); self.ScrollItemChats = null;
        }

        public static void Refresh(this DlgChat self)
        {
            int count = self.Root().GetComponent<ChatComponent>().GetChatMessageCount();
            self.ScrollItemChats = self.AddUIScrollItems(self.ScrollItemChats, count);
            self.View.E_ChatLoopVerticalScrollRect.SetVisible(true, count);
            self.View.E_ChatLoopVerticalScrollRect.RefillCellsFromEnd();
        }

        public static void OnChatItemLoopHandler(this DlgChat self, Transform trans, int index)
        {
            Scroll_Item_chat scrollItemChat = self.ScrollItemChats[index].BindTrans(trans);
            ChatInfo chatInfo = self.Root().GetComponent<ChatComponent>().GetChatMessageByIndex(index);
            scrollItemChat.E_NameText.SetText(chatInfo.Name + ":");
            scrollItemChat.E_ContentText.SetText(chatInfo.Message);
        }
        public static async ETTask OnSendMessageClickHandler(this DlgChat self)
        {
            try
            {
                int errorCode = await ChatHelper.SendMessage(self.Root(), self.View.E_MsgInputField.text);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.View.E_MsgInputField.text = "";
                self.Refresh();
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
            }
        }

    }
}