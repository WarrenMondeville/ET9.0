using System;

namespace ET.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    [FriendOf(typeof(GateMapComponent))]
    [FriendOf(typeof(UnitGateComponent))]
    [FriendOf(typeof(RoleInfo))]
    public class C2G_EnterGameHandler : MessageSessionHandler<C2G_EnterGame, G2C_EnterGame>
    {
        protected override async ETTask Run(Session session, C2G_EnterGame request, G2C_EnterGame response)
        {
            Scene gateRoot = session.Root();
            if (gateRoot.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {gateRoot.SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetComponent<SessionLockingComponent>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                return;
            }

            SessionPlayerComponent sessionPlayerComponent = session.GetComponent<SessionPlayerComponent>();
            if (sessionPlayerComponent == null)
            {
                response.Error = ErrorCode.ERR_SessionPlayerError;
                return;
            }

            Player player = sessionPlayerComponent.Player;
            if (player == null || player.IsDisposed)
            {
                response.Error = ErrorCode.ERR_NonePlayerError;
                return;
            }

            long instanceId = session.InstanceId;
            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await gateRoot.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.LoginGate, player.Account.GetHashCode()))
                {
                    if (instanceId != session.InstanceId || player.IsDisposed)
                    {
                        response.Error = ErrorCode.ERR_SessionPlayerError;
                        return;
                    }

                    if (session.GetComponent<SessionStateComponent>() != null &&
                        session.GetComponent<SessionStateComponent>().State == SessionState.Game)
                    {
                        response.Error = ErrorCode.ERR_SessionStateError;
                        return;
                    }

                    if (player.PlayerState == PlayerState.Game)
                    {
                        try
                        {
                            IResponse reqEnter = await gateRoot.GetComponent<MessageLocationSenderComponent>().Get(LocationType.Unit).Call(
                                player.UnitId, G2M_RequestEnterGameState.Create());
                            if (reqEnter.Error == ErrorCode.ERR_Success)
                            {
                                // 顶号登录成功
                                response.MyId = player.UnitId;
                                return;
                            }

                            Log.Error($"re-enter game failed {reqEnter.Error} | {reqEnter.Message}");
                            response.Error = ErrorCode.ERR_ReEnterGameError;
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().NoContext();
                        }
                        catch (Exception e)
                        {
                            Log.Error("re-enter game failed" + e);
                            response.Error = ErrorCode.ERR_ReEnterGameError2;
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().NoContext();
                            throw;
                        }

                        return;
                    }

                    try
                    {
                        (bool isNewPlayer, Unit unit) = await UnitHelper.LoadUnit(player);
                        unit.AddComponent<UnitGateComponent, long>(session.InstanceId);

                        // 登录聊天服务器
                        player.ChatInfoInstanceId = await EnterWorldChatServer(unit, session);
                        // 玩家unit上线后的初始化操作
                        await UnitHelper.InitUnit(unit, isNewPlayer);

                        long unitId = unit.Id;
                        response.MyId = unitId;

                        StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(session.Zone(), "Map1");
                        await TransferHelper.Transfer(unit, startSceneConfig.ActorId, startSceneConfig.Name);
                        player.UnitId = unitId;

                        SessionStateComponent sessionStateComponent = session.GetComponent<SessionStateComponent>();
                        if (sessionStateComponent == null)
                        {
                            sessionStateComponent = session.AddComponent<SessionStateComponent>();
                        }

                        sessionStateComponent.State = SessionState.Game;
                        player.PlayerState = PlayerState.Game;
                    }
                    catch (Exception e)
                    {
                        Log.Error($"enter game error account:{player.Account} role:{player.Id} {e}");
                        response.Error = ErrorCode.ERR_ReEnterGameError;
                        await DisconnectHelper.KickPlayer(player, true);
                        session.Disconnect().NoContext();
                    }
                }
            }
            await ETTask.CompletedTask;
        }

        private async ETTask<long> EnterWorldChatServer(Unit unit, Session session)
        {
            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(unit.Zone(), "Chat");

            Chat2G_EnterChat chat2GEnterChat = await unit.Root().GetComponent<MessageSender>().Call(startSceneConfig.ActorId, G2Chat_EnterChat.Create().With(__m => { __m.UnitId = unit.Id; __m.Name = unit.GetChild<RoleInfo>(unit.Id).Name; __m.GateSessionActorId = session.InstanceId; })) as Chat2G_EnterChat;
            if (chat2GEnterChat == null)
            {
                return 0;
            }
            return chat2GEnterChat.ChatInfoUnitInstanceId;
        }
    }
}
