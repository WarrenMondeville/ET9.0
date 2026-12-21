using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ET.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_LoginAccountHandler: MessageSessionHandler<C2A_LoginAccount, A2C_LoginAccount>
    {
        protected override async ETTask Run(Session session, C2A_LoginAccount request, A2C_LoginAccount response)
        {
            Scene root = session.Root();
            if (root.SceneType != SceneType.Account)
            {
                Log.Error($"request scene error: {root.SceneType}");
                session.Dispose();
                return;
            }

            session.RemoveComponent<SessionAcceptTimeoutComponent>();
            // 阻挡同一个玩家的多次请求
            if (session.GetComponent<SessionLockingComponent>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().NoContext();
                return;
            }

            if (string.IsNullOrEmpty(request.AccountName) || string.IsNullOrEmpty(request.Password))
            {
                response.Error = ErrorCode.ERR_LoginInfoError;
                session.Disconnect().NoContext();
                return;
            }

            if (!Regex.IsMatch(request.AccountName.Trim(), @"^[A-Za-z0-9]+$"))
            {
                response.Error = ErrorCode.ERR_AcountNameFormError;
                session.Disconnect().NoContext();
                return;
            }

            if (!Regex.IsMatch(request.Password.Trim(), @"^[A-Za-z0-9]+$"))
            {
                response.Error = ErrorCode.ERR_PasswordFormError;
                session.Disconnect().NoContext();
                return;
            }

            using (session.AddComponent<SessionLockingComponent>())
            {
                using (await root.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.LoginAccount, request.AccountName.Trim().GetHashCode()))
                {
                    DBComponent dbComponent = root.GetComponent<DBManagerComponent>().GetZoneDB(root.Zone());
                    List<Account> accountInfoList = await dbComponent.Query<Account>(d => d.AccountName == request.AccountName.Trim());
                    Account account = null;
                    if (accountInfoList != null && accountInfoList.Count > 0)
                    {
                        account = accountInfoList[0];
                        if (account.AccountType == (int)AccountType.BlackList)
                        {
                            response.Error = ErrorCode.ERR_AccountInBlackListError;
                            session.Disconnect().NoContext();
                            return;
                        }

                        if (!account.Password.Equals(request.Password))
                        {
                            response.Error = ErrorCode.ERR_LoginPasswordError;
                            session.Disconnect().NoContext();
                            return;
                        }
                    }
                    else
                    {
                        account = session.AddChild<Account>();
                        account.AccountName = request.AccountName.Trim();
                        account.Password = request.Password;
                        account.CreateTime = TimeInfo.Instance.ServerNow();
                        account.AccountType = (int)AccountType.General;
                        await dbComponent.Save(account);
                    }

                    StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(root.Zone(), "LoginCenter");
                    L2A_LoginAccountResponse loginAccountResponse = (L2A_LoginAccountResponse) await root.GetComponent<MessageSender>().Call(
                        startSceneConfig.ActorId, A2L_LoginAccountRequest.Create().With(__m => { __m.AccountId = account.Id; }));
                    if (loginAccountResponse.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = loginAccountResponse.Error;
                        session.Disconnect().NoContext();
                        return;
                    }

                    // 将原有的玩家踢下线
                    long accountSessionInstanceId = root.GetComponent<AccountSessionsComponent>().Get(account.Id);
                    Session otherSession = ServerRuntimeHelper.FindSession(root, accountSessionInstanceId);
                    otherSession?.Send(A2C_Disconnect.Create().With(__m => { __m.Error = 0; }));
                    otherSession?.Disconnect().NoContext();

                    AccountSessionsComponent accountSessionsComponent = root.GetComponent<AccountSessionsComponent>();
                    if (accountSessionsComponent == null)
                    {
                        accountSessionsComponent = root.AddComponent<AccountSessionsComponent>();
                    }
                    accountSessionsComponent.Add(account.Id, session.InstanceId);
                    session.AddComponent<AccountCheckOutTimeComponent, long>(account.Id);

                    string token = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandomNumber(int.MinValue, int.MaxValue).ToString();
                    TokenComponent tokenComponent = root.GetComponent<TokenComponent>();
                    if (tokenComponent == null)
                    {
                        tokenComponent = root.AddComponent<TokenComponent>();
                    }
                    tokenComponent.Add(account.Id, token);
                    response.AccountId = account.Id;
                    response.Token = token;
                    if (account.Parent == session)
                    {
                        account.Dispose();
                    }
                }
            }
            await ETTask.CompletedTask;
        }
    }
}
