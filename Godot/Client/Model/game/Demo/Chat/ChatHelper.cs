using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    public static class ChatHelper
    {
        public static async UniTask<int> SendMessage(Scene scene, string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return ErrorCode.ERR_ChatMessageEmpty;
            }

            Chat2C_SendChatInfo chat2CSendChatInfo = null;

            try
            {
                chat2CSendChatInfo =
                        await scene.GetNode<ClientSenderNode>().Call(C2Chat_SendChatInfo.Create().With(__m => { __m.ChatMessage = message; })) as
                                Chat2C_SendChatInfo;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (chat2CSendChatInfo.Error!= ErrorCode.ERR_Success)
            {
                return chat2CSendChatInfo.Error;
            }

            return ErrorCode.ERR_Success;
        }
    }
}