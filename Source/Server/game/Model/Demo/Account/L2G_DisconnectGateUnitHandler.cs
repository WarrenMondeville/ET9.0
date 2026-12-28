using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Gate)]
    public class L2G_DisconnectGateUnitHandler: MessageHandler<Scene, L2G_DisconnectGateUnit, G2L_DisconnectGateUnit>
    {
        protected override async UniTask Run(Scene scene, L2G_DisconnectGateUnit request, G2L_DisconnectGateUnit response)
        {
            long accountId = request.AccountId;

            // 顶号登录操作
            using (await scene.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginGate, accountId.GetHashCode()))
            {
                PlayerNode playerNode = scene.GetNode<PlayerNode>();
                Player player = playerNode.Get(accountId);
                if (player == null)
                {
                    await UniTask.CompletedTask;
                    return;
                }
                scene.GetNode<GateSessionKeyNode>().Remove(accountId);
                Session gateSession = ServerRuntimeHelper.FindSession(scene, player.SessionInstanceId);
                if (gateSession != null && !gateSession.IsDisposed)
                {
                    SessionPlayerNode sessionPlayerNode = gateSession.GetNode<SessionPlayerNode>();
                    if (sessionPlayerNode != null)
                    {
                        sessionPlayerNode.IsLoginAgain = true;
                    }
                    gateSession.Send(A2C_Disconnect.Create().With(__m => { __m.Error = ErrorCode.ERR_OtherAccountLogin; }));
                    gateSession.Disconnect().Forget();
                }

                player.SessionInstanceId = 0;
                player.AddNode<PlayerOfflineOutTimeNode>();
            }
            await UniTask.CompletedTask;
        }
    }
}
