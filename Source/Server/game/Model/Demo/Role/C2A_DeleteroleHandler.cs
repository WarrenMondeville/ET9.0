using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_DeleteroleHandler : MessageSessionHandler<C2A_DeletRole, A2C_DeletRole>
    {
        protected override async UniTask Run(Session session, C2A_DeletRole request, A2C_DeletRole response)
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
                    var roleInfos = await session.Root().GetNode<DBManagerNode>().GetZoneDB(session.Zone()).Query<RoleInfo>(
                        d => d.Id == request.RoleInfoId && d.ServerId == request.ServerId);

                    if (roleInfos == null || roleInfos.Count == 0)
                    {
                        response.Error = ErrorCode.ERR_RoleNoExit;
                        return;
                    }

                    var roleInfo = roleInfos[0];
                    session.AddChild(roleInfo);
                    roleInfo.State = (int) RoleInfoState.Freeze;

                    await session.Root().GetNode<DBManagerNode>().GetZoneDB(session.Zone()).Save(roleInfo);
                    response.DeletedRoleInfoId = roleInfo.Id;
                    roleInfo?.Dispose();
                }
            }
            await UniTask.CompletedTask;
        }
    }
}