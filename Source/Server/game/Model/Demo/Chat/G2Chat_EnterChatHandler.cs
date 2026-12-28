using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [MessageHandler(SceneType.Chat)]
    public class G2Chat_EnterChatHandler: MessageHandler<Scene, G2Chat_EnterChat, Chat2G_EnterChat>
    {
        protected override async UniTask Run(Scene scene, G2Chat_EnterChat request, Chat2G_EnterChat response)
        {
            ChatInfoUnitsNode node = scene.GetNode<ChatInfoUnitsNode>();
            ChatInfoUnit chatInfoUnit = node.GetChild<ChatInfoUnit>(request.UnitId);
            if (chatInfoUnit == null)
            {
                chatInfoUnit = node.AddChildWithId<ChatInfoUnit>(request.UnitId);
                chatInfoUnit.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
                chatInfoUnit.GateSessionId = request.GateSessionActorId;
                chatInfoUnit.Name = request.Name;
                node.ChatInfoUnits[request.UnitId] = chatInfoUnit;
                await chatInfoUnit.Root().GetNode<LocationProxyNode>().AddLocation(chatInfoUnit, LocationType.Player);
            }
            response.ChatInfoUnitInstanceId = chatInfoUnit.Id;
        }
    }
}
