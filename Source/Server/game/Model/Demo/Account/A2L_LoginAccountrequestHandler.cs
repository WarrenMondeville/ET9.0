using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.LoginCenter)]
    public class A2L_LoginAccountrequestHandler: MessageHandler<Scene, A2L_LoginAccountRequest, L2A_LoginAccountResponse>
    {
        protected override async UniTask Run(Scene scene, A2L_LoginAccountRequest request, L2A_LoginAccountResponse response)
        {
            long accountId = request.AccountId;

            using (await scene.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginCenterLock, accountId.GetHashCode()))
            {
                if (!scene.GetNode<LoginInfoRecordNode>().IsExit(accountId))
                {
                    return;
                }

                // 当前登录账号的区服
                int zone = scene.GetNode<LoginInfoRecordNode>().Get(accountId);
                StartSceneConfig gateconfig = RealmGateAddressHelper.GetGate(zone, accountId);
                G2L_DisconnectGateUnit g2LDisconnectGateUnit = (G2L_DisconnectGateUnit) await scene.Root().GetNode<MessageSender>().Call(
                    gateconfig.ActorId, L2G_DisconnectGateUnit.Create().With(__m => { __m.AccountId = accountId; }));
                response.Error = g2LDisconnectGateUnit.Error;
            }
        }
    }
}
