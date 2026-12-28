using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_LoginAccountHandler: MessageSessionHandler<C2A_LoginAccount, A2C_LoginAccount>
    {
        protected override async UniTask Run(Session session, C2A_LoginAccount request, A2C_LoginAccount response)
        {
            Scene root = session.Root();
            if (root.SceneType != SceneType.Account)
            {
                Log.Error($"request scene error: {root.SceneType}");
                session.Dispose();
                return;
            }

            session.RemoveNode<SessionAcceptTimeoutNode>();
            // 阻挡同一个玩家的多次请求
            if (session.GetNode<SessionLockingNode>() != null)
            {
                response.Error = ErrorCode.ERR_RequestRepeatedly;
                session.Disconnect().Forget();
                return;
            }

            if (string.IsNullOrEmpty(request.AccountName) || string.IsNullOrEmpty(request.Password))
            {
                response.Error = ErrorCode.ERR_LoginInfoError;
                session.Disconnect().Forget();
                return;
            }

            if (!Regex.IsMatch(request.AccountName.Trim(), @"^[A-Za-z0-9]+$"))
            {
                response.Error = ErrorCode.ERR_AcountNameFormError;
                session.Disconnect().Forget();
                return;
            }

            if (!Regex.IsMatch(request.Password.Trim(), @"^[A-Za-z0-9]+$"))
            {
                response.Error = ErrorCode.ERR_PasswordFormError;
                session.Disconnect().Forget();
                return;
            }

            using (session.AddNode<SessionLockingNode>())
            {
                using (await root.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginAccount, request.AccountName.Trim().GetHashCode()))
                {
                    DBNode dbNode = root.GetNode<DBManagerNode>().GetZoneDB(root.Zone());
                    List<Account> accountInfoList = await dbNode.Query<Account>(d => d.AccountName == request.AccountName.Trim());
                    Account account = null;
                    if (accountInfoList != null && accountInfoList.Count > 0)
                    {
                        account = accountInfoList[0];
                        if (account.AccountType == (int)AccountType.BlackList)
                        {
                            response.Error = ErrorCode.ERR_AccountInBlackListError;
                            session.Disconnect().Forget();
                            return;
                        }

                        if (!account.Password.Equals(request.Password))
                        {
                            response.Error = ErrorCode.ERR_LoginPasswordError;
                            session.Disconnect().Forget();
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
                        await dbNode.Save(account);
                    }

                    StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(root.Zone(), "LoginCenter");
                    L2A_LoginAccountResponse loginAccountResponse = (L2A_LoginAccountResponse) await root.GetNode<MessageSender>().Call(
                        startSceneConfig.ActorId, A2L_LoginAccountRequest.Create().With(__m => { __m.AccountId = account.Id; }));
                    if (loginAccountResponse.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = loginAccountResponse.Error;
                        session.Disconnect().Forget();
                        return;
                    }

                    // 将原有的玩家踢下线
                    long accountSessionInstanceId = root.GetNode<AccountSessionsNode>().Get(account.Id);
                    Session otherSession = ServerRuntimeHelper.FindSession(root, accountSessionInstanceId);
                    otherSession?.Send(A2C_Disconnect.Create().With(__m => { __m.Error = 0; }));
                    if (otherSession != null)
                    {
                        otherSession.Disconnect().Forget();
                    }

                    AccountSessionsNode accountSessionsNode = root.GetNode<AccountSessionsNode>();
                    if (accountSessionsNode == null)
                    {
                        accountSessionsNode = root.AddNode<AccountSessionsNode>();
                    }
                    accountSessionsNode.Add(account.Id, session.InstanceId);
                    session.AddNode<AccountCheckOutTimeNode, long>(account.Id);

                    string token = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandomNumber(int.MinValue, int.MaxValue).ToString();
                    TokenNode tokenNode = root.GetNode<TokenNode>();
                    if (tokenNode == null)
                    {
                        tokenNode = root.AddNode<TokenNode>();
                    }
                    tokenNode.Add(account.Id, token);
                    response.AccountId = account.Id;
                    response.Token = token;
                    if (account.Parent == session)
                    {
                        account.Dispose();
                    }
                }
            }
            await UniTask.CompletedTask;
        }
    }
}
