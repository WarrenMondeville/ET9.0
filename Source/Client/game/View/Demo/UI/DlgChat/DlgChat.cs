using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(ChatInfo))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgChat :Entity,IAwake,IUILogic
	{

		public DlgChatViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgChatViewComponent>();}
		public Dictionary<int, Scroll_Item_chat> ScrollItemChats { get; set; } = new();

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgChat>(this.View.E_closeButton);
		    this.View.E_SendButton.AddListenerAsync(this.OnSendMessageClickHandler);
		    this.View.E_ChatLoopVerticalScrollRect.AddItemRefreshListener(this.OnChatItemLoopHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.Refresh();
		}

		public void OnHideWindow()
		{
		    this.RemoveUIScrollItems(this.ScrollItemChats); this.ScrollItemChats = null;
		}

		public void Refresh()
		{
		    int count = this.Root().GetComponent<ChatComponent>().GetChatMessageCount();
		    this.ScrollItemChats = this.AddUIScrollItems(this.ScrollItemChats, count);
		    this.View.E_ChatLoopVerticalScrollRect.SetVisible(true, count);
		    this.View.E_ChatLoopVerticalScrollRect.RefillCellsFromEnd();
		}

		public void OnChatItemLoopHandler(Transform trans, int index)
		{
		    Scroll_Item_chat scrollItemChat = this.ScrollItemChats[index].BindTrans(trans);
		    ChatInfo chatInfo = this.Root().GetComponent<ChatComponent>().GetChatMessageByIndex(index);
		    scrollItemChat.E_NameText.SetText(chatInfo.Name + ":");
		    scrollItemChat.E_ContentText.SetText(chatInfo.Message);
		}

		public async ETTask OnSendMessageClickHandler()
		{
		    try
		    {
		        int errorCode = await ChatHelper.SendMessage(this.Root(), this.View.E_MsgInputField.text);
		        if (errorCode != ErrorCode.ERR_Success)
		        {
		            Log.Error(errorCode.ToString());
		            return;
		        }

		        this.View.E_MsgInputField.text = "";
		        this.Refresh();
		    }
		    catch (Exception e)
		    {
		       Log.Error(e.ToString());
		    }
		}
	}
}
