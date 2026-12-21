using System;
using System.Net.Sockets;

namespace ET.Client
{
    [MessageHandler(SceneType.NetClient)]
    public class Main2NetClient_LoginAccountHandler: MessageHandler<Scene, Main2NetClient_LoginAccount, NetClient2Main_LoginAccount>
    {
        protected override async ETTask Run(Scene root, Main2NetClient_LoginAccount request, NetClient2Main_LoginAccount response)
        {
            root.RemoveComponent<RouterAddressComponent>();
            root.RemoveComponent<NetComponent>();
            root.AddComponent<NetComponent, IKcpTransport>(new UdpTransport(AddressFamily.InterNetwork));
            root.GetComponent<FiberParentComponent>().ParentFiberId = request.OwnerFiberId;

            NetComponent netComponent = root.GetComponent<NetComponent>();
            Session session = null;
            try
            {
                session = netComponent.Create(NetworkHelper.ToIPEndPoint(request.Address));
                string password = MD5Helper.StringMD5(request.Password);
                A2C_LoginAccount a2CLoginAccount = (A2C_LoginAccount) await session.Call(C2A_LoginAccount.Create().With(__m => { __m.AccountName = request.AccountName; __m.Password = password; }));
                if (a2CLoginAccount.Error != ErrorCode.ERR_Success)
                {
                    response.Error = a2CLoginAccount.Error;
                    response.Message = a2CLoginAccount.Message;
                    session.Dispose();
                    return;
                }

                session.AddComponent<PingComponent>();
                SessionComponent sessionComponent = root.GetComponent<SessionComponent>();
                if (sessionComponent == null)
                {
                    sessionComponent = root.AddComponent<SessionComponent>();
                }
                sessionComponent.Session = session;
                response.AccountId = a2CLoginAccount.AccountId;
                response.Token = a2CLoginAccount.Token;
            }
            catch (Exception e)
            {
                Log.Error(e);
                session?.Dispose();
                response.Error = ErrorCode.ERR_NetWorkError;
            }
        }
    }
}
