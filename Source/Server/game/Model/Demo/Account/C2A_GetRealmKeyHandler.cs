using System;

namespace ET.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_GetRealmKeyHandler: MessageSessionHandler<C2A_GetRealmKey, A2C_GetReamKey>
    {
        protected override async ETTask Run(Session session, C2A_GetRealmKey request, A2C_GetReamKey response)
        {
            Scene root = session.Root();
            if (root.SceneType != SceneType.Account)
            {
                Log.Error($"request scene error: {root.SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetComponent<SessionLockingComponent>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().NoContext();
                return;
            }

            string token = root.GetComponent<TokenComponent>().Get(request.AccountId);
            if (token == null || token != request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session.Disconnect().NoContext();
                return;
            }

            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await root.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.LoginAccount, request.AccountId))
                {
                    StartSceneConfig startSceneConfig = RealmGateAddressHelper.GetRealm(request.ServerId);
                    R2A_GetRealmKey r2AGetRealmKey = (R2A_GetRealmKey) await root.GetComponent<MessageSender>().Call(
                        startSceneConfig.ActorId, A2R_GetRealmKey.Create().With(__m => { __m.AccountId = request.AccountId; }));
                    if (r2AGetRealmKey.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = r2AGetRealmKey.Error;
                        session.Disconnect().NoContext();
                        return;
                    }

                    response.RealmKey = r2AGetRealmKey.RealmKey;
                    response.RealmAddress = startSceneConfig.OuterIPPort.ToString();
                }
            }
            await ETTask.CompletedTask;
        }
    }
}
