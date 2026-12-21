using System;

namespace ET.Server
{
    [MessageHandler(SceneType.LoginCenter)]
    public class A2L_LoginAccountrequestHandler: MessageHandler<Scene, A2L_LoginAccountRequest, L2A_LoginAccountResponse>
    {
        protected override async ETTask Run(Scene scene, A2L_LoginAccountRequest request, L2A_LoginAccountResponse response)
        {
            long accountId = request.AccountId;

            using (await scene.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.LoginCenterLock, accountId.GetHashCode()))
            {
                if (!scene.GetComponent<LoginInfoRecordComponent>().IsExit(accountId))
                {
                    return;
                }

                // 当前登录账号的区服
                int zone = scene.GetComponent<LoginInfoRecordComponent>().Get(accountId);
                StartSceneConfig gateconfig = RealmGateAddressHelper.GetGate(zone, accountId);
                G2L_DisconnectGateUnit g2LDisconnectGateUnit = (G2L_DisconnectGateUnit) await scene.Root().GetComponent<MessageSender>().Call(
                    gateconfig.ActorId, L2G_DisconnectGateUnit.Create().With(__m => { __m.AccountId = accountId; }));
                response.Error = g2LDisconnectGateUnit.Error;
            }
        }
    }
}
