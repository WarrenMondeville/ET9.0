using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class Chat2C_NoticeChatInfoHandler : MessageHandler<Scene, Chat2C_NoticeChatInfo>
    {
        protected override async UniTask Run(Scene scene, Chat2C_NoticeChatInfo message)
        {
            ChatInfo chatInfo = scene.Root().GetNode<ChatNode>().AddChild<ChatInfo>(true);
            chatInfo.Name = message.Name;
            chatInfo.Message = message.ChatMessage;
            scene.Root().GetNode<ChatNode>().Add(chatInfo);
            EventSystem.Instance.Publish(scene.Root(),new EventType.UpdateChatInfo() { ClientScene = scene.Root() });
            await UniTask.CompletedTask;
        }
    }
}