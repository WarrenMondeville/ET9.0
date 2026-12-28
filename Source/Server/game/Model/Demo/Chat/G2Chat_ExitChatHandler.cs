using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [MessageHandler(SceneType.Chat)]
    public class G2Chat_ExitChatHandler: MessageLocationHandler<ChatInfoUnit, G2Chat_ExitChat, Chat2G_ExitChat>
    {
        protected override async UniTask Run(ChatInfoUnit unit, G2Chat_ExitChat request, Chat2G_ExitChat response)
        {
            await unit.Root().GetNode<LocationProxyNode>().RemoveLocation(unit, LocationType.Player);
            unit.Dispose();
            await UniTask.CompletedTask;
        }
    }
}
