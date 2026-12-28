using Cysharp.Threading.Tasks;
using System;
using System.Net;
using System.Net.Sockets;

namespace Lemon.Client
{
    [MessageHandler(SceneType.NetClient)]
    public class Main2NetClient_LoginHandler: MessageHandler<Scene, Main2NetClient_Login, NetClient2Main_Login>
    {
        protected override async UniTask Run(Scene root, Main2NetClient_Login request, NetClient2Main_Login response)
        {
            string account = request.Account;
            string password = request.Password;
            // 创建一个LemonModel层的Session
            root.RemoveNode<RouterAddressNode>();
            // 获取路由跟realmDispatcher地址
            RouterAddressNode routerAddressNode =
                    root.AddNode<RouterAddressNode, string>(request.Address);
            await routerAddressNode.Init();
#if UNITY_WEBGL
            root.AddNode<NetNode, IKcpTransport>(new WebSocketTransport(routerAddressNode.AddressFamily));
#else
            root.AddNode<NetNode, IKcpTransport>(new UdpTransport(routerAddressNode.AddressFamily));
#endif
            root.GetNode<FiberParentNode>().ParentFiberId = request.OwnerFiberId;

            NetNode netNode = root.GetNode<NetNode>();
            
            IPEndPoint realmAddress = routerAddressNode.GetRealmAddress(account);


            R2C_Login r2CLogin;
            using (Session session = await netNode.CreateRouterSession(realmAddress, account, password))
            {
                C2R_Login c2RLogin = C2R_Login.Create();
                c2RLogin.Account = account;
                c2RLogin.Password = password;
                r2CLogin = (R2C_Login)await session.Call(c2RLogin);
            }

            // 创建一个gate Session,并且保存到SessionNode中
            Session gateSession = await netNode.CreateRouterSession(NetworkHelper.ToIPEndPoint(r2CLogin.Address), account, password);
            gateSession.AddNode<ClientSessionErrorNode>();
            root.AddNode<SessionNode>().Session = gateSession;
            C2G_LoginGate c2GLoginGate = C2G_LoginGate.Create();
            c2GLoginGate.Key = r2CLogin.Key;
            c2GLoginGate.GateId = r2CLogin.GateId;
            G2C_LoginGate g2CLoginGate = (G2C_LoginGate)await gateSession.Call(c2GLoginGate);


            Log.Debug("登陆gate成功!");

            response.PlayerId = g2CLoginGate.PlayerId;
        }
    }
}