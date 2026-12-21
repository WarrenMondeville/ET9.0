using System;


namespace ET.Server
{
    [FriendOf(typeof (ET.Server.RoleInfo))]
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_CreateRoleHandler: MessageSessionHandler<C2A_CreateRole, A2C_CreateRole>
    {
        protected override async ETTask Run(Session session, C2A_CreateRole request, A2C_CreateRole response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetComponent<SessionLockingComponent>()!=null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().NoContext();
                return;
            }
            
            string token = session.Root().GetComponent<TokenComponent>().Get(request.AccountId);
            if (token == null || token != request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session?.Disconnect().NoContext();
                return;
            }

            if (string.IsNullOrEmpty(request.Name))
            {
                response.Error = ErrorCode.ERR_RoleNameIsNull;
                return;
            }

            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await session.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.CreateRole, request.AccountId))
                {
                    var roleInfos = await session.Root().GetComponent<DBManagerComponent>().GetZoneDB(session.Zone()).Query<RoleInfo>(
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

                    await session.Root().GetComponent<DBManagerComponent>().GetZoneDB(session.Zone()).Save<RoleInfo>(newRoleInfo);
                    response.RoleInfo = newRoleInfo.ToMessage();
                    newRoleInfo?.Dispose();
                }
            }
        }
    }
}