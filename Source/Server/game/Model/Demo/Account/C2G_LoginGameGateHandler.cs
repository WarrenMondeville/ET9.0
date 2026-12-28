using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    public class C2G_LoginGameGateHandler : MessageSessionHandler<C2G_LoginGameGate, G2C_LoginGameGate>
    {
        protected override async UniTask Run(Session session, C2G_LoginGameGate request, G2C_LoginGameGate response)
        {
            Scene domainScene = session.Root();
            if (domainScene.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {domainScene.SceneType}");
                session.Dispose();
                return;
            }

            session.RemoveNode<SessionAcceptTimeoutNode>();
            // 防止重复请求
            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().Forget();
                return;
            }

            string token = domainScene.GetNode<GateSessionKeyNode>().Get(request.Account);
            if (token == null || token != request.key)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session.Disconnect().Forget();
                return;
            }

            domainScene.GetNode<GateSessionKeyNode>().Remove(request.Account);

            long instanceId = session.InstanceId;
            using (session.AddNode<SessionLockingNode>())
            {
                using (await domainScene.GetNode<CoroutineLockNode>().Wait((int)CoroutineLockType.LoginGate, request.Account.GetHashCode()))
                {
                    if (instanceId != session.InstanceId)
                    {
                        return;
                    }

                    // 通知登录中心服,记录本次登录的服务器Zone
                    StartSceneConfig config = StartSceneConfigCategory.Instance.LoginCenterConfig;
                    L2G_AddLoginRecord l2GAddLogin = (L2G_AddLoginRecord) await domainScene.GetNode<MessageSender>().Call(
                        config.ActorId, G2L_AddLoginRecord.Create().With(__m => { __m.AccountId = request.Account; __m.ServerId = domainScene.Zone(); }));
                    if (l2GAddLogin.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = l2GAddLogin.Error;
                        session.Disconnect().Forget();
                        return;
                    }

                    SessionStateNode sessionStateNode = session.GetNode<SessionStateNode>();
                    if (sessionStateNode == null)
                    {
                        sessionStateNode = session.AddNode<SessionStateNode>();
                    }
                    sessionStateNode.State = SessionState.Normal;

                    PlayerNode playerNode = domainScene.GetNode<PlayerNode>();
                    Player player = playerNode.Get(request.Account);
                    if (player == null)
                    {
                        // 添加一个新的GateUnit
                        player = playerNode.AddChildWithId<Player, long, long>(request.RoleId, request.Account, request.RoleId);
                        player.PlayerState = PlayerState.Gate;
                        playerNode.Add(player);
                    }
                    else
                    {
                        player.RemoveNode<PlayerOfflineOutTimeNode>();
                        player.UnitId = request.RoleId;
                    }

                    PlayerSessionNode playerSessionNode = player.GetNode<PlayerSessionNode>();
                    if (playerSessionNode == null)
                    {
                        playerSessionNode = player.AddNode<PlayerSessionNode>();
                        playerSessionNode.AddNode<MailBoxNode, int>(MailBoxType.GateSession);
                        await playerSessionNode.Root().GetNode<LocationProxyNode>().AddLocation(playerSessionNode, LocationType.GateSession);
                    }
                    playerSessionNode.Session = session;

                    SessionPlayerNode sessionPlayerNode = session.AddNode<SessionPlayerNode>();
                    sessionPlayerNode.PlayerId = player.Id;
                    sessionPlayerNode.Player = player;
                    sessionPlayerNode.AccountId = player.Account;
                    sessionPlayerNode.IsLoginAgain = false;
                    player.SessionInstanceId = session.InstanceId;
                }
            }
            await UniTask.CompletedTask;
        }
    }
}
