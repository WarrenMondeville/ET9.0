using System;

namespace ET.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    [FriendOf(typeof(SessionPlayerComponent))]
    public class C2G_LoginGameGateHandler : MessageSessionHandler<C2G_LoginGameGate, G2C_LoginGameGate>
    {
        protected override async ETTask Run(Session session, C2G_LoginGameGate request, G2C_LoginGameGate response)
        {
            Scene domainScene = session.Root();
            if (domainScene.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {domainScene.SceneType}");
                session.Dispose();
                return;
            }

            session.RemoveComponent<SessionAcceptTimeoutComponent>();
            // 防止重复请求
            if (session.GetComponent<SessionLockingComponent>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().NoContext();
                return;
            }

            string token = domainScene.GetComponent<GateSessionKeyComponent>().Get(request.Account);
            if (token == null || token != request.key)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session.Disconnect().NoContext();
                return;
            }

            domainScene.GetComponent<GateSessionKeyComponent>().Remove(request.Account);

            long instanceId = session.InstanceId;
            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await domainScene.GetComponent<CoroutineLockComponent>().Wait((int)CoroutineLockType.LoginGate, request.Account.GetHashCode()))
                {
                    if (instanceId != session.InstanceId)
                    {
                        return;
                    }

                    // 通知登录中心服,记录本次登录的服务器Zone
                    StartSceneConfig config = StartSceneConfigCategory.Instance.LoginCenterConfig;
                    L2G_AddLoginRecord l2GAddLogin = (L2G_AddLoginRecord) await domainScene.GetComponent<MessageSender>().Call(
                        config.ActorId, G2L_AddLoginRecord.Create().With(__m => { __m.AccountId = request.Account; __m.ServerId = domainScene.Zone(); }));
                    if (l2GAddLogin.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = l2GAddLogin.Error;
                        session.Disconnect().NoContext();
                        return;
                    }

                    SessionStateComponent sessionStateComponent = session.GetComponent<SessionStateComponent>();
                    if (sessionStateComponent == null)
                    {
                        sessionStateComponent = session.AddComponent<SessionStateComponent>();
                    }
                    sessionStateComponent.State = SessionState.Normal;

                    PlayerComponent playerComponent = domainScene.GetComponent<PlayerComponent>();
                    Player player = playerComponent.Get(request.Account);
                    if (player == null)
                    {
                        // 添加一个新的GateUnit
                        player = playerComponent.AddChildWithId<Player, long, long>(request.RoleId, request.Account, request.RoleId);
                        player.PlayerState = PlayerState.Gate;
                        playerComponent.Add(player);
                    }
                    else
                    {
                        player.RemoveComponent<PlayerOfflineOutTimeComponent>();
                        player.UnitId = request.RoleId;
                    }

                    PlayerSessionComponent playerSessionComponent = player.GetComponent<PlayerSessionComponent>();
                    if (playerSessionComponent == null)
                    {
                        playerSessionComponent = player.AddComponent<PlayerSessionComponent>();
                        playerSessionComponent.AddComponent<MailBoxComponent, int>(MailBoxType.GateSession);
                        await playerSessionComponent.Root().GetComponent<LocationProxyComponent>().AddLocation(playerSessionComponent, LocationType.GateSession);
                    }
                    playerSessionComponent.Session = session;

                    SessionPlayerComponent sessionPlayerComponent = session.AddComponent<SessionPlayerComponent>();
                    sessionPlayerComponent.PlayerId = player.Id;
                    sessionPlayerComponent.Player = player;
                    sessionPlayerComponent.AccountId = player.Account;
                    sessionPlayerComponent.IsLoginAgain = false;
                    player.SessionInstanceId = session.InstanceId;
                }
            }
            await ETTask.CompletedTask;
        }
    }
}
