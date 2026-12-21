namespace ET.Client
{
    [FriendOf(typeof(ChatComponent))]
    public static class ChatComponentSystem
    {

        public static void Add(this ChatComponent self, ChatInfo chatInfo)
        {
            //客户端最大值留存100条世界聊天消息
            if (self.ChatMessageQueue.Count>=100)
            {
                EntityRef<ChatInfo> oldChatInfo = self.ChatMessageQueue.Dequeue();
                oldChatInfo.Entity?.Dispose();
            }
            self.ChatMessageQueue.Enqueue(chatInfo);
        }

        public static int GetChatMessageCount(this ChatComponent self)
        {
            return self.ChatMessageQueue.Count;
        }
        
        public static ChatInfo GetChatMessageByIndex(this ChatComponent self,int index)
        {
            int tempIndex = 0;
            foreach (EntityRef<ChatInfo> chatInfoRef in self.ChatMessageQueue)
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
