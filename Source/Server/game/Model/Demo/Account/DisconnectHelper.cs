using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    public static class DisconnectHelper
    {
        public static async UniTask KickPlayer(Player player, bool isException = false)
        {
            if (player == null || player.IsDisposed)
            {
                return;
            }

            long instanceId = player.InstanceId;
            Scene root = player.Root();

            using (await root.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginGate, player.Account.GetHashCode()))
            {
                if (player.IsDisposed || instanceId != player.InstanceId)
                {
                    return;
                }

                if (!isException)
                {
                    switch (player.PlayerState)
                    {
                        case PlayerState.Disconnect:
                            break;
                        case PlayerState.Gate:
                            break;
                        case PlayerState.Game:
                            if (player.UnitId != 0)
                            {
                                await root.GetNode<MessageLocationSenderNode>().Get(LocationType.Unit).Call(
                                    player.UnitId, G2M_RequestExitGame.Create());
                            }
                            if (player.ChatInfoInstanceId != 0)
                            {
                                await root.GetNode<MessageLocationSenderNode>().Get(LocationType.Player).Call(
                                    player.ChatInfoInstanceId, G2Chat_ExitChat.Create());
                            }
                            StartSceneConfig loginCenterConfig = StartSceneConfigCategory.Instance.LoginCenterConfig;
                            await root.GetNode<MessageSender>().Call(loginCenterConfig.ActorId, G2L_RemoveLoginRecord.Create().With(__m => { __m.AccountId = player.Account; __m.ServerId = player.Zone(); }));
                            break;
                    }
                }

                player.PlayerState = PlayerState.Disconnect;
                root.GetNode<PlayerNode>()?.Remove(player.Account);
                player.Dispose();
                // 防止player身上组件有异步函数操作,等待0.3秒
                await root.GetNode<TimerNode>().WaitAsync(300);
            }
        }
    }
}
