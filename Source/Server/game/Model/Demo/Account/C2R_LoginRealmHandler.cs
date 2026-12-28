using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Realm)]
    public class C2R_LoginRealmHandler: MessageSessionHandler<C2R_LoginRealm, R2C_LoginRealm>
    {
        protected override async UniTask Run(Session session, C2R_LoginRealm request, R2C_LoginRealm response)
        {
            Scene domainScene = session.Root();
            if (domainScene.SceneType != SceneType.Realm)
            {
                Log.Error($"request scene error: {domainScene.SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().Forget();
                return;
            }

            string token = domainScene.GetNode<TokenNode>().Get(request.AccountId);
            if (token == null || token != request.RealmTokenKey)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session.Disconnect().Forget();
                return;
            }

            domainScene.GetNode<TokenNode>().Remove(request.AccountId);

            using (session.AddNode<SessionLockingNode>())
            {
                using (await domainScene.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginRealm, request.AccountId))
                {
                    // 取模固定分配一个gate
                    StartSceneConfig config = RealmGateAddressHelper.GetGate(domainScene.Zone(), request.AccountId);
                    G2R_GetLoginGateKey g2RGetLoginGateKey = (G2R_GetLoginGateKey) await domainScene.GetNode<MessageSender>().Call(
                        config.ActorId, R2G_GetLoginGateKey.Create().With(__m => { __m.AccountId = request.AccountId; }));
                    if (g2RGetLoginGateKey.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = g2RGetLoginGateKey.Error;
                        return;
                    }

                    response.GateSessionKey = g2RGetLoginGateKey.GateSessionKey;
                    response.GateAddress = config.OuterIPPort.ToString();
                }
            }
            await UniTask.CompletedTask;
        }
    }
}
