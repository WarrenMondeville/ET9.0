using System.Collections.Generic;

namespace ET.Client
{
    //[ChildType(typeof (ChatInfo))]
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class ChatComponent: Entity, IAwake, IDestroy
    {
        public Queue<EntityRef<ChatInfo>> ChatMessageQueue = new Queue<EntityRef<ChatInfo>>(100);

        public void Add(ChatInfo chatInfo)
        {
            //客户端最大值留存100条世界聊天消息
            if (this.ChatMessageQueue.Count>=100)
            {
                EntityRef<ChatInfo> oldChatInfo = this.ChatMessageQueue.Dequeue();
                oldChatInfo.Entity?.Dispose();
            }
            this.ChatMessageQueue.Enqueue(chatInfo);
        }

        public int GetChatMessageCount()
        {
            return this.ChatMessageQueue.Count;
        }

        public ChatInfo GetChatMessageByIndex(int index)
        {
            int tempIndex = 0;
            foreach (EntityRef<ChatInfo> chatInfoRef in this.ChatMessageQueue)
            {
                if (tempIndex == index)
                {
                    return chatInfoRef.Entity;
                }

                ++tempIndex;
            }

            return null;
        }
    }
}
