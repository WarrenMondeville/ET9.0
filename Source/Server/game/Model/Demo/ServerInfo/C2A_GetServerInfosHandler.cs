using System;
using System.Collections.Generic;

namespace ET.Server
{
    [MessageSessionHandler(SceneType.Account)]
    public class C2A_GetServerInfosHandler:MessageSessionHandler<C2A_GetServerInfos,A2C_GetServerInfos>
    {
        protected override async ETTask Run(Session session, C2A_GetServerInfos request, A2C_GetServerInfos response)
        {
            if (session.Root().SceneType != SceneType.Account)
            {
                Log.Error($"请求的Scene错误,当前Scene为:{session.Root().SceneType}");
                session.Dispose();
                return;
            }

            string token = session.Root().GetComponent<TokenComponent>().Get(request.AccountId);
            if (token == null ||token!=request.Token)
            {
                response.Error = ErrorCode.ERR_TokenError;
                session?.Disconnect().NoContext();
                return;
            }

            response.ServerInfoList = new List<ServerInfoProto>();
            foreach (ServerInfo serverInfo in session.Root().GetComponent<ServerInfoManagerComponent>().GetServerInfos())
            {
                response.ServerInfoList.Add(serverInfo.ToMessage());
            }

            await ETTask.CompletedTask;
        }
    }
    
}