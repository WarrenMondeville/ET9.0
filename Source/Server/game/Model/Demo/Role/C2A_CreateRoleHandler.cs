using Cysharp.Threading.Tasks;
using System;


namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_CreateRoleHandler: MessageSessionHandler<C2A_CreateRole, A2C_CreateRole>
    {
        protected override async UniTask Run(Session session, C2A_CreateRole request, A2C_CreateRole response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetNode<SessionLockingNode>()!=null)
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

            if (string.IsNullOrEmpty(request.Name))
            {
                response.Error = ErrorCode.ERR_RoleNameIsNull;
                return;
            }

            using (session.AddNode<SessionLockingNode>())
            {
                using (await session.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.CreateRole, request.AccountId))
                {
                    var roleInfos = await session.Root().GetNode<DBManagerNode>().GetZoneDB(session.Zone()).Query<RoleInfo>(
                        d => d.Name == request.Name && d.ServerId == request.ServerId);

                    if (roleInfos != null && roleInfos.Count > 0)
                    {
                        response.Error = ErrorCode.ERR_RoleNameSame;
                        return;
                    }

                    RoleInfo newRoleInfo = session.AddChildWithId<RoleInfo>(IdGenerater.Instance.GenerateId());
                    newRoleInfo.Name = request.Name;
                    newRoleInfo.State = (int) RoleInfoState.Normal;
                    newRoleInfo.ServerId = request.ServerId;
                    newRoleInfo.AccountId = request.AccountId;
                    newRoleInfo.CreateTime = TimeInfo.Instance.ServerNow();
                    newRoleInfo.LastLoginTime = 0;

                    await session.Root().GetNode<DBManagerNode>().GetZoneDB(session.Zone()).Save<RoleInfo>(newRoleInfo);
                    response.RoleInfo = newRoleInfo.ToMessage();
                    newRoleInfo?.Dispose();
                }
            }
        }
    }
}