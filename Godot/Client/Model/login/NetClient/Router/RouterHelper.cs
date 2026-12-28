using Cysharp.Threading.Tasks;
using System;
using System.Net;

namespace Lemon.Client
{
    public static partial class RouterHelper
    {
        // 注册router
        public static async UniTask<Session> CreateRouterSession(this NetNode netNode, IPEndPoint address, string account, string password)
        {
            uint localConn = (uint)(account.GetLongHashCode() ^ password.GetLongHashCode() ^ RandomGenerator.RandUInt32());
            (uint recvLocalConn, IPEndPoint routerAddress) = await GetRouterAddress(netNode, address, localConn, 0);

            if (recvLocalConn == 0)
            {
                throw new Exception($"get router fail: {netNode.Root().Id} {address}");
            }
            
            Log.Info($"get router: {recvLocalConn} {routerAddress}");

            Session routerSession = netNode.Create(routerAddress, address, recvLocalConn);
            routerSession.AddNode<PingNode>();
            routerSession.AddNode<RouterCheckNode>();
            
            return routerSession;
        }
        
        public static async UniTask<(uint, IPEndPoint)> GetRouterAddress(this NetNode netNode, IPEndPoint address, uint localConn, uint remoteConn)
        {
            Log.Info($"start get router address: {netNode.Root().Id} {address} {localConn} {remoteConn}");
            //return (RandomHelper.RandUInt32(), address);
            RouterAddressNode routerAddressNode = netNode.Root().GetNode<RouterAddressNode>();
            IPEndPoint routerInfo = routerAddressNode.GetAddress();
            
            uint recvLocalConn = await netNode.Connect(routerInfo, address, localConn, remoteConn);
            
            Log.Info($"finish get router address: {netNode.Root().Id} {address} {localConn} {remoteConn} {recvLocalConn} {routerInfo}");
            return (recvLocalConn, routerInfo);
        }

        // 向router申请
        private static async UniTask<uint> Connect(this NetNode netNode, IPEndPoint routerAddress, IPEndPoint realAddress, uint localConn, uint remoteConn)
        {
            uint synFlag = remoteConn == 0? KcpProtocalType.RouterSYN : KcpProtocalType.RouterReconnectSYN;

            // 注意，session也以localConn作为id，所以这里不能用localConn作为id
            long id = (long)(((ulong)localConn << 32) | remoteConn);
            using RouterConnector routerConnector = netNode.AddChildWithId<RouterConnector>(id);
            
            int count = 20;
            byte[] sendCache = new byte[512];

            uint connectId = RandomGenerator.RandUInt32();
            sendCache.WriteTo(0, synFlag);
            sendCache.WriteTo(1, localConn);
            sendCache.WriteTo(5, remoteConn);
            sendCache.WriteTo(9, connectId);
            byte[] addressBytes = realAddress.ToString().ToByteArray();
            Array.Copy(addressBytes, 0, sendCache, 13, addressBytes.Length);
            TimerNode timerNode = netNode.Root().GetNode<TimerNode>();
            Log.Info($"router connect: {localConn} {remoteConn} {routerAddress} {realAddress}");

            long lastSendTimer = 0;

            while (true)
            {
                long timeNow = TimeInfo.Instance.ClientFrameTime();
                if (timeNow - lastSendTimer > 300)
                {
                    if (--count < 0)
                    {
                        Log.Error($"router connect timeout fail! {localConn} {remoteConn} {routerAddress} {realAddress}");
                        return 0;
                    }

                    lastSendTimer = timeNow;
                    // 发送
                    routerConnector.Connect(sendCache, 0, addressBytes.Length + 13, routerAddress);
                }

                await timerNode.WaitFrameAsync();
                
                if (routerConnector.Flag == 0)
                {
                    continue;
                }

                return localConn;
            }
        }
    }
}