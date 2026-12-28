using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_GetRoleHandler: MessageSessionHandler<C2A_GetRoles, A2C_GetRoles>
    {
        protected override async UniTask Run(Session session, C2A_GetRoles request, A2C_GetRoles response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().Forget();
                return;
            }

            string token = session.Root().GetNode<TokenNode>().Get(request.AccountId);
            if (token == null || token != request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                if (session != null)
                {
                    session.Disconnect().Forget();
                }
                return;
            }

            using (session.AddNode<SessionLockingNode>())
            {
                using (await session.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.CreateRole, request.AccountId))
                {
                    var roleInfos = await session.Root().GetNode<DBManagerNode>().GetZoneDB(session.Zone()).Query<RoleInfo>(d =>
                            d.AccountId == request.AccountId && d.ServerId == request.ServerId && d.State == (int) RoleInfoState.Normal);

                    if (roleInfos == null && roleInfos.Count == 0)
                    {
                        return;
                    }

                    response.RoleInfo = new List<RoleInfoProto>();
                    foreach (RoleInfo roleInfo in roleInfos)
                    {
                        response.RoleInfo.Add(roleInfo.ToMessage());
                    }

                }
            }
        }
    }
}