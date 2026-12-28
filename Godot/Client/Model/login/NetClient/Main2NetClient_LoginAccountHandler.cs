using Cysharp.Threading.Tasks;
using System;
using System.Net.Sockets;

namespace Lemon.Client
{
    [MessageHandler(SceneType.NetClient)]
    public class Main2NetClient_LoginAccountHandler: MessageHandler<Scene, Main2NetClient_LoginAccount, NetClient2Main_LoginAccount>
    {
        protected override async UniTask Run(Scene root, Main2NetClient_LoginAccount request, NetClient2Main_LoginAccount response)
        {
            root.RemoveNode<RouterAddressNode>();
            root.RemoveNode<NetNode>();
            root.AddNode<NetNode, IKcpTransport>(new UdpTransport(AddressFamily.InterNetwork));
            root.GetNode<FiberParentNode>().ParentFiberId = request.OwnerFiberId;

            NetNode netNode = root.GetNode<NetNode>();
            Session session = null;
            try
            {
                session = netNode.Create(NetworkHelper.ToIPEndPoint(request.Address));
                string password = MD5Helper.StringMD5(request.Password);
                A2C_LoginAccount a2CLoginAccount = (A2C_LoginAccount) await session.Call(C2A_LoginAccount.Create().With(__m => { __m.AccountName = request.AccountName; __m.Password = password; }));
                if (a2CLoginAccount.Error != ErrorCode.ERR_Success)
                {
                    response.Error = a2CLoginAccount.Error;
                    response.Message = a2CLoginAccount.Message;
                    session.Dispose();
                    return;
                }

                session.AddNode<PingNode>();
                SessionNode sessionNode = root.GetNode<SessionNode>();
                if (sessionNode == null)
                {
                    sessionNode = root.AddNode<SessionNode>();
                }
                sessionNode.Session = session;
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
