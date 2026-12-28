using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_GetServerInfosHandler:MessageSessionHandler<C2A_GetServerInfos,A2C_GetServerInfos>
    {
        protected override async UniTask Run(Session session, C2A_GetServerInfos request, A2C_GetServerInfos response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            string token = session.Root().GetNode<TokenNode>().Get(request.AccountId);
            if (token == null ||token!=request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                if (session != null)
                {
                    session.Disconnect().Forget();
                }
                return;
            }

            response.ServerInfoList = new List<ServerInfoProto>();
            foreach (ServerInfo serverInfo in session.Root().GetNode<ServerInfoManagerNode>().GetServerInfos())
            {
                response.ServerInfoList.Add(serverInfo.ToMessage());
            }

            await UniTask.CompletedTask;
        }
    }
    
}