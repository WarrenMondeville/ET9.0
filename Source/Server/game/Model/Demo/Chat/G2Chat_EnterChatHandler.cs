namespace ET.Server
{
    [FriendOf(typeof(ChatInfoUnit))]
    [FriendOf(typeof(ChatInfoUnitsComponent))]
    [MessageHandler(SceneType.Chat)]
    public class G2Chat_EnterChatHandler: MessageHandler<Scene, G2Chat_EnterChat, Chat2G_EnterChat>
    {
        protected override async ETTask Run(Scene scene, G2Chat_EnterChat request, Chat2G_EnterChat response)
        {
            ChatInfoUnitsComponent component = scene.GetComponent<ChatInfoUnitsComponent>();
            ChatInfoUnit chatInfoUnit = component.GetChild<ChatInfoUnit>(request.UnitId);
            if (chatInfoUnit == null)
            {
                chatInfoUnit = component.AddChildWithId<ChatInfoUnit>(request.UnitId);
                chatInfoUnit.AddComponent<MailBoxComponent, int>(MailBoxType.UnOrderedMessage);
                chatInfoUnit.GateSessionId = request.GateSessionActorId;
                chatInfoUnit.Name = request.Name;
                component.ChatInfoUnits[request.UnitId] = chatInfoUnit;
                await chatInfoUnit.Root().GetComponent<LocationProxyComponent>().AddLocation(chatInfoUnit, LocationType.Player);
            }
            response.ChatInfoUnitInstanceId = chatInfoUnit.Id;
        }
    }
}
