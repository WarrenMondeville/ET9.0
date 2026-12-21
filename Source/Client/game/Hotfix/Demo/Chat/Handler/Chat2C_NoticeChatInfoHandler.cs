namespace ET.Client
{
    [FriendOf(typeof(ChatInfo))]
    [MessageHandler(SceneType.StateSync)]
    public class Chat2C_NoticeChatInfoHandler : MessageHandler<Scene, Chat2C_NoticeChatInfo>
    {
        protected override async ETTask Run(Scene scene, Chat2C_NoticeChatInfo message)
        {
            ChatInfo chatInfo = scene.Root().GetComponent<ChatComponent>().AddChild<ChatInfo>(true);
            chatInfo.Name = message.Name;
            chatInfo.Message = message.ChatMessage;
            scene.Root().GetComponent<ChatComponent>().Add(chatInfo);
            EventSystem.Instance.Publish(scene.Root(),new EventType.UpdateChatInfo() { ClientScene = scene.Root() });
            await ETTask.CompletedTask;
        }
    }
}