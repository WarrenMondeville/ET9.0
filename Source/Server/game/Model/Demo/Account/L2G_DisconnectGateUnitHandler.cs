using System;

namespace ET.Server
{
    [MessageHandler(SceneType.Gate)]
    public class L2G_DisconnectGateUnitHandler: MessageHandler<Scene, L2G_DisconnectGateUnit, G2L_DisconnectGateUnit>
    {
        protected override async ETTask Run(Scene scene, L2G_DisconnectGateUnit request, G2L_DisconnectGateUnit response)
        {
            long accountId = request.AccountId;

            // 顶号登录操作
            using (await scene.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.LoginGate, accountId.GetHashCode()))
            {
                PlayerComponent playerComponent = scene.GetComponent<PlayerComponent>();
                Player player = playerComponent.Get(accountId);
                if (player == null)
                {
                    await ETTask.CompletedTask;
                    return;
                }
                scene.GetComponent<GateSessionKeyComponent>().Remove(accountId);
                Session gateSession = ServerRuntimeHelper.FindSession(scene, player.SessionInstanceId);
                if (gateSession != null && !gateSession.IsDisposed)
                {
                    SessionPlayerComponent sessionPlayerComponent = gateSession.GetComponent<SessionPlayerComponent>();
                    if (sessionPlayerComponent != null)
                    {
                        sessionPlayerComponent.IsLoginAgain = true;
                    }
                    gateSession.Send(A2C_Disconnect.Create().With(__m => { __m.Error = ErrorCode.ERR_OtherAccountLogin; }));
                    gateSession.Disconnect().NoContext();
                }

                player.SessionInstanceId = 0;
                player.AddComponent<PlayerOfflineOutTimeComponent>();
            }
            await ETTask.CompletedTask;
        }
    }
}
