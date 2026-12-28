using Cysharp.Threading.Tasks;
using System;


namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    public class C2G_LoginGateHandler : MessageSessionHandler<C2G_LoginGate, G2C_LoginGate>
    {
        protected override async UniTask Run(Session session, C2G_LoginGate request, G2C_LoginGate response)
        {
            Scene root = session.Root();
            string account = root.GetNode<GateSessionKeyNode>().Get(request.Key);
            if (account == null)
            {
                response.Error = ErrorCode.ERR_ConnectGateKeyError;
                response.Message = "Gate key验证失败!";
                return;
            }
            
            session.RemoveNode<SessionAcceptTimeoutNode>();

            PlayerNode playerNode = root.GetNode<PlayerNode>();
            Player player = playerNode.GetByAccount(account);
            if (player == null)
            {
                player = playerNode.AddChild<Player, string>(account);
                playerNode.Add(player);
                PlayerSessionNode playerSessionNode = player.AddNode<PlayerSessionNode>();
                playerSessionNode.AddNode<MailBoxNode, int>(MailBoxType.GateSession);
                await playerSessionNode.Root().GetNode<LocationProxyNode>().AddLocation(playerSessionNode, LocationType.GateSession);
			
                player.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
                await player.Root().GetNode<LocationProxyNode>().AddLocation(player, LocationType.Player);
			
                session.AddNode<SessionPlayerNode>().Player = player;
                playerSessionNode.Session = session;
            }
            else
            {
                throw new Exception("not write");
            }

            response.PlayerId = player.Id;
            await UniTask.CompletedTask;
        }
    }
}