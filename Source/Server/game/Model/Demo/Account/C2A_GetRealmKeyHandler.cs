using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_GetRealmKeyHandler: MessageSessionHandler<C2A_GetRealmKey, A2C_GetReamKey>
    {
        protected override async UniTask Run(Session session, C2A_GetRealmKey request, A2C_GetReamKey response)
        {
            Scene root = session.Root();
            if (root.SceneType != SceneType.Account)
            {
                Log.Error($"request scene error: {root.SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().Forget();
                return;
            }

            string token = root.GetNode<TokenNode>().Get(request.AccountId);
            if (token == null || token != request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session.Disconnect().Forget();
                return;
            }

            using (session.AddNode<SessionLockingNode>())
            {
                using (await root.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginAccount, request.AccountId))
                {
                    StartSceneConfig startSceneConfig = RealmGateAddressHelper.GetRealm(request.ServerId);
                    R2A_GetRealmKey r2AGetRealmKey = (R2A_GetRealmKey) await root.GetNode<MessageSender>().Call(
                        startSceneConfig.ActorId, A2R_GetRealmKey.Create().With(__m => { __m.AccountId = request.AccountId; }));
                    if (r2AGetRealmKey.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = r2AGetRealmKey.Error;
                        session.Disconnect().Forget();
                        return;
                    }

                    response.RealmKey = r2AGetRealmKey.RealmKey;
                    response.RealmAddress = startSceneConfig.OuterIPPort.ToString();
                }
            }
            await UniTask.CompletedTask;
        }
    }
}
