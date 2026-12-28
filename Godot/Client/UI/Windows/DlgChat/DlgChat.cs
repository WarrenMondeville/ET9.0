using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgChat : Entity, IUILogic
    {
        public DlgChatViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgChatViewNode>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgChat>(this.View.CloseButton);
            this.View.SendButton.AddListenerAsync(this.OnSendMessageClickHandler);
            this.View.ChatList.Configure("res://Assets/UI/Items/Item_chat.tscn", minWidth: 560, minHeight: 44);
            this.View.ChatList.AddItemRefreshListener(this.OnChatItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
        }

        public void Refresh()
        {
            int count = this.Root().GetNode<ChatNode>().GetChatMessageCount();
            this.View.ChatList.SetVisible(true, count);
        }

        public void OnChatItemLoopHandler(Control item, int index)
        {
            ChatInfo chatInfo = this.Root().GetNode<ChatNode>().GetChatMessageByIndex(index);
            if (chatInfo == null)
            {
                return;
            }
            item.Find<Label>("E_Name")?.SetText(chatInfo.Name + ":");
            item.Find<Label>("E_Content")?.SetText(chatInfo.Message);
        }

        public async UniTask OnSendMessageClickHandler()
        {
            try
            {
                string message = this.View.MsgInput?.Text ?? "";
                int errorCode = await ChatHelper.SendMessage(this.Root(), message);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                if (this.View.MsgInput != null)
                {
                    this.View.MsgInput.Text = "";
                }
                this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
