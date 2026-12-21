using System;

namespace ET.Server
{
    [FriendOf(typeof(RoleInfo))]
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_DeleteroleHandler : MessageSessionHandler<C2A_DeletRole, A2C_DeletRole>
    {
        protected override async ETTask Run(Session session, C2A_DeletRole request, A2C_DeletRole response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            if (session.GetComponent<SessionLockingComponent>() != null)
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

            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await session.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.CreateRole, request.AccountId))
                {
                    var roleInfos = await session.Root().GetComponent<DBManagerComponent>().GetZoneDB(session.Zone()).Query<RoleInfo>(
                        d => d.Id == request.RoleInfoId && d.ServerId == request.ServerId);

                    if (roleInfos == null || roleInfos.Count == 0)
                    {
                        response.Error = ErrorCode.ERR_RoleNoExit;
                        return;
                    }

                    var roleInfo = roleInfos[0];
                    session.AddChild(roleInfo);
                    roleInfo.State = (int) RoleInfoState.Freeze;

                    await session.Root().GetComponent<DBManagerComponent>().GetZoneDB(session.Zone()).Save(roleInfo);
                    response.DeletedRoleInfoId = roleInfo.Id;
                    roleInfo?.Dispose();
                }
            }
            await ETTask.CompletedTask;
        }
    }
}