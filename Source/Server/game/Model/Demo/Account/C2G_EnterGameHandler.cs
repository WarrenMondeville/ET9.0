using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    public class C2G_EnterGameHandler : MessageSessionHandler<C2G_EnterGame, G2C_EnterGame>
    {
        protected override async UniTask Run(Session session, C2G_EnterGame request, G2C_EnterGame response)
        {
            Scene gateRoot = session.Root();
            if (gateRoot.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {gateRoot.SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                return;
            }

            SessionPlayerNode sessionPlayerNode = session.GetNode<SessionPlayerNode>();
            if (sessionPlayerNode == null)
            {
                response.Error = ErrorCode.ERR_SessionPlayerError;
                return;
            }

            Player player = sessionPlayerNode.Player;
            if (player == null || player.IsDisposed)
            {
                response.Error = ErrorCode.ERR_NonePlayerError;
                return;
            }

            long instanceId = session.InstanceId;
            using (session.AddNode<SessionLockingNode>())
            {
                using (await gateRoot.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginGate, player.Account.GetHashCode()))
                {
                    if (instanceId != session.InstanceId || player.IsDisposed)
                    {
                        response.Error = ErrorCode.ERR_SessionPlayerError;
                        return;
                    }

                    if (session.GetNode<SessionStateNode>() != null &&
                        session.GetNode<SessionStateNode>().State == SessionState.Game)
                    {
                        response.Error = ErrorCode.ERR_SessionStateError;
                        return;
                    }

                    if (player.PlayerState == PlayerState.Game)
                    {
                        try
                        {
                            IResponse reqEnter = await gateRoot.GetNode<MessageLocationSenderNode>().Get(LocationType.Unit).Call(
                                player.UnitId, G2M_RequestEnterGameState.Create());
                            if (reqEnter.Error == ErrorCode.ERR_Success)
                            {
                                // 顶号登录成功
                                response.MyId = player.UnitId;
                                SessionStateNode stateNode = session.GetNode<SessionStateNode>();
                                if (stateNode == null)
                                {
                                    stateNode = session.AddNode<SessionStateNode>();
                                }
                                stateNode.State = SessionState.Game;
                                return;
                            }

                            Log.Error($"re-enter game failed {reqEnter.Error} | {reqEnter.Message}");
                            response.Error = ErrorCode.ERR_ReEnterGameError;
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().Forget();
                        }
                        catch (Exception e)
                        {
                            Log.Error("re-enter game failed" + e);
                            response.Error = ErrorCode.ERR_ReEnterGameError2;
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().Forget();
                            throw;
                        }

                        return;
                    }

                    try
                    {
                        (bool isNewPlayer, Unit unit) = await UnitHelper.LoadUnit(player);
                        unit.AddNode<UnitGateNode, long>(session.InstanceId);

                        // 登录聊天服务器
                        player.ChatInfoInstanceId = await EnterWorldChatServer(unit, session);
                        // 玩家unit上线后的初始化操作
                        await UnitHelper.InitUnit(unit, isNewPlayer);

                        long unitId = unit.Id;
                        response.MyId = unitId;

                        StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(session.Zone(), "Map1");
                        await TransferHelper.Transfer(unit, startSceneConfig.ActorId, startSceneConfig.Name);
                        player.UnitId = unitId;

                        SessionStateNode sessionStateNode = session.GetNode<SessionStateNode>();
                        if (sessionStateNode == null)
                        {
                            sessionStateNode = session.AddNode<SessionStateNode>();
                        }

                        sessionStateNode.State = SessionState.Game;
                        player.PlayerState = PlayerState.Game;
                    }
                    catch (Exception e)
                    {
                        Log.Error($"enter game error account:{player.Account} role:{player.Id} {e}");
                        response.Error = ErrorCode.ERR_ReEnterGameError;
                        await DisconnectHelper.KickPlayer(player, true);
                        session.Disconnect().Forget();
                    }
                }
            }
            await UniTask.CompletedTask;
        }

        private async UniTask<long> EnterWorldChatServer(Unit unit, Session session)
        {
            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(unit.Zone(), "Chat");

            Chat2G_EnterChat chat2GEnterChat = await unit.Root().GetNode<MessageSender>().Call(startSceneConfig.ActorId, G2Chat_EnterChat.Create().With(__m => { __m.UnitId = unit.Id; __m.Name = unit.GetChild<RoleInfo>(unit.Id).Name; __m.GateSessionActorId = session.InstanceId; })) as Chat2G_EnterChat;
            if (chat2GEnterChat == null)
            {
                return 0;
            }
            return chat2GEnterChat.ChatInfoUnitInstanceId;
        }
    }
}
