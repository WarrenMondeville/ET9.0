using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace ET.Server
{
    
    [EnableMethod]
    [FriendOf(typeof(RouterNode))]
    [ComponentOf(typeof(Scene))]
    public partial class RouterComponent: Entity, IAwake<IPEndPoint, string>, IDestroy, IUpdate
    {
        public IKcpTransport OuterUdp;
        public IKcpTransport OuterTcp;
        public IKcpTransport InnerSocket;
        public EndPoint IPEndPoint = new IPEndPoint(IPAddress.Any, 0);

        public byte[] Cache = new byte[1500];

        public Queue<uint> checkTimeout = new();

        public long LastCheckTime = 0;

        private void Awake(IPEndPoint outerAddress, string innerIP)
        {
        #if UNITY_WEBGL
            this.OuterTcp = new WebSocketTransport(outerAddress);
        #else
            this.OuterTcp = new TcpTransport(outerAddress);
            this.OuterUdp = new UdpTransport(outerAddress);
        #endif

            this.InnerSocket = new UdpTransport(new IPEndPoint(IPAddress.Parse(innerIP), 0));
        }

        private void Destroy()
        {
            this.OuterUdp?.Dispose();
            this.OuterTcp?.Dispose();
            this.InnerSocket.Dispose();
            this.IPEndPoint = null;
        }

        private void Update()
        {
            this.OuterUdp?.Update();
            this.OuterTcp?.Update();
            this.InnerSocket.Update();
            long timeNow = TimeInfo.Instance.ClientNow();
            this.RecvOuterUdp(timeNow);
            this.RecvOuterTcp(timeNow);
            this.RecvInner(timeNow);

            // 每秒钟检查一次
            if (timeNow - this.LastCheckTime > 1000)
            {
                this.CheckConnectTimeout(timeNow);
                this.LastCheckTime = timeNow;
            }
        }

        private IPEndPoint CloneAddress()
        {
            IPEndPoint ipEndPoint = (IPEndPoint) this.IPEndPoint;
            return new IPEndPoint(ipEndPoint.Address, ipEndPoint.Port);
        }

        // 接收tcp消息
        private void RecvOuterTcp(long timeNow)
        {
            while (this.OuterTcp != null && this.OuterTcp.Available() > 0)
            {
                try
                {
                    int messageLength = this.OuterTcp.Recv(this.Cache, ref this.IPEndPoint);
                    this.RecvOuterHandler(messageLength, timeNow, this.OuterTcp);
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
        }

        // 接收udp消息
        private void RecvOuterUdp(long timeNow)
        {
            while (this.OuterUdp != null && this.OuterUdp.Available() > 0)
            {
                try
                {
                    int messageLength = this.OuterUdp.Recv(this.Cache, ref this.IPEndPoint);
                    this.RecvOuterHandler(messageLength, timeNow, this.OuterUdp);
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
        }

        private void CheckConnectTimeout(long timeNow)
        {
            int n = this.checkTimeout.Count < 10? this.checkTimeout.Count : 10;
            for (int i = 0; i < n; ++i)
            {
                uint id = this.checkTimeout.Dequeue();
                RouterNode node = this.GetChild<RouterNode>(id);
                if (node == null)
                {
                    continue;
                }

                // 已经连接上了
                switch (node.Status)
                {
                    case RouterStatus.Sync:
                        // 超时了
                        if (timeNow > node.LastRecvOuterTime + 10 * 1000)
                        {
                            this.OnError(id, ErrorCode.ERR_KcpRouterConnectFail);
                            continue;
                        }
                        break;
                    case RouterStatus.Msg:
                        // 比session超时应该多10秒钟
                        if (timeNow > node.LastRecvOuterTime + SessionIdleCheckerComponent.SessionTimeoutTime + 10 * 1000)
                        {
                            this.OnError(id, ErrorCode.ERR_KcpRouterTimeout);
                            continue;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                this.checkTimeout.Enqueue(id);
            }
        }

        private void RecvInner(long timeNow)
        {
            while (this.InnerSocket != null && this.InnerSocket.Available() > 0)
            {
                try
                {
                    int messageLength = this.InnerSocket.Recv(this.Cache, ref this.IPEndPoint);
                    this.RecvInnerHandler(messageLength, timeNow);
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
        }

        private void RecvOuterHandler(int messageLength, long timeNow, IKcpTransport transport)
        {
            // 长度小于1，不是正常的消息
            if (messageLength < 1)
            {
                return;
            }
            // accept
            byte flag = this.Cache[0];
            switch (flag)
            {
                case KcpProtocalType.RouterReconnectSYN:
                {
                    if (messageLength < 13)
                    {
                        break;
                    }

                    uint outerConn = BitConverter.ToUInt32(this.Cache, 1);
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 5);
                    uint connectId = BitConverter.ToUInt32(this.Cache, 9);
                    string realAddress = this.Cache.ToStr(13, messageLength - 13);

                    // RouterAck之后ConnectIdNodes会删除，加入到OuterNodes中来
                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Info($"router create reconnect: {this.IPEndPoint} {realAddress} {outerConn} {innerConn}");
                        routerNode = this.New(realAddress, outerConn, innerConn, connectId, this.CloneAddress());
                    }

                    // 不是自己的，outerConn冲突, 直接break,也就是说这个软路由上有个跟自己outerConn冲突的连接，就不能连接了
                    // 这个路由连接不上，客户端会换个软路由，所以没关系
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"kcp router router reconnect inner conn diff1: {routerNode.OuterIpEndPoint} {(IPEndPoint) this.IPEndPoint}");
                        break;
                    }

                    if (routerNode.OuterConn != outerConn)
                    {
                        Log.Warning($"kcp router router reconnect outer conn diff1: {routerNode.OuterIpEndPoint} {(IPEndPoint) this.IPEndPoint}");
                        break;
                    }

                    // reconnect检查了InnerConn跟OuterConn，到这里肯定保证了是同一客户端, 如果connectid不一样，证明是两次不同的连接,可以删除老的连接
                    if (routerNode.ConnectId != connectId)
                    {
                        Log.Warning($"kcp router router reconnect connectId diff, maybe router count too less: {connectId} {routerNode.ConnectId} {routerNode.OuterIpEndPoint} {(IPEndPoint) this.IPEndPoint}");
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterSame);
                        break;
                    }

                    // 校验内网地址
                    if (routerNode.InnerAddress != realAddress)
                    {
                        Log.Warning($"router sync error2: {routerNode.OuterConn} {routerNode.InnerAddress} {outerConn} {realAddress}");
                        break;
                    }

                    if (++routerNode.RouterSyncCount > 40)
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterRouterSyncCountTooMuchTimes);
                        break;
                    }
                    routerNode.KcpTransport = transport;
                    // 转发到内网
                    this.Cache.WriteTo(0, KcpProtocalType.RouterReconnectSYN);
                    this.Cache.WriteTo(1, outerConn);
                    this.Cache.WriteTo(5, innerConn);
                    this.InnerSocket.Send(this.Cache, 0, 9, routerNode.InnerIpEndPoint, ChannelType.Connect);

                    if (!routerNode.CheckOuterCount(timeNow))
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterTooManyPackets);
                    }

                    break;
                }
                case KcpProtocalType.RouterSYN:
                {
                    if (messageLength < 13)
                    {
                        break;
                    }
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 1);
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 5);
                    uint connectId = BitConverter.ToUInt32(this.Cache, 9);
                    string realAddress = this.Cache.ToStr(13, messageLength - 13);

                    // innerconn会在ack的时候赋值，所以routersync过程绝对是routerNode.InnerConn绝对是0
                    if (innerConn != 0)
                    {
                        Log.Warning($"kcp router syn status innerConn != 0: {outerConn} {innerConn}");
                        break;
                    }
                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        routerNode = this.New(realAddress, outerConn, innerConn, connectId, this.CloneAddress());
                        Log.Info($"router create: {realAddress} {outerConn} {innerConn} {routerNode.OuterIpEndPoint}");
                    }

                    if (routerNode.Status != RouterStatus.Sync)
                    {
                        Log.Warning($"kcp router syn status error: {outerConn} {innerConn} {routerNode.InnerConn}");
                        break;
                    }

                    // innerconn会在ack的时候赋值，所以routersync过程绝对是routerNode.InnerConn绝对是0
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"kcp router syn status InnerConn != 0: {outerConn} {innerConn} {routerNode.InnerConn}");
                        break;
                    }

                    if (++routerNode.RouterSyncCount > 40)
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterRouterSyncCountTooMuchTimes);
                        break;
                    }

                    // 这里因为InnerConn是0，无法保证连接是同一客户端发过来的，所以这里如果connectid不同，则break。注意逻辑跟reconnect不一样
                    if (routerNode.ConnectId != connectId)
                    {
                        Log.Warning($"kcp router router connect connectId diff, maybe router count too less: {connectId} {routerNode.ConnectId} {routerNode.OuterIpEndPoint} {(IPEndPoint) this.IPEndPoint}");
                        break;
                    }

                    // 校验内网地址
                    if (routerNode.InnerAddress != realAddress)
                    {
                        Log.Warning($"router sync error2: {routerNode.OuterConn} {routerNode.InnerAddress} {outerConn} {realAddress}");
                        break;
                    }

                    routerNode.KcpTransport = transport;
                    this.Cache.WriteTo(0, KcpProtocalType.RouterACK);
                    this.Cache.WriteTo(1, routerNode.InnerConn);
                    this.Cache.WriteTo(5, routerNode.OuterConn);
                    routerNode.KcpTransport.Send(this.Cache, 0, 9, routerNode.OuterIpEndPoint, ChannelType.Accept);

                    if (!routerNode.CheckOuterCount(timeNow))
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterTooManyPackets);
                    }

                    break;
                }
                case KcpProtocalType.SYN:
                {
                    // 长度!=13，不是accpet消息
                    if (messageLength != 9)
                    {
                        break;
                    }
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 1); // remote
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 5);

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router syn not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    if (++routerNode.SyncCount > 20)
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterSyncCountTooMuchTimes);
                        break;
                    }

                    // 校验ip，连接过程中ip不能变化, 主要防止第三方攻击，一般问题不大
                    IPEndPoint ipEndPoint = (IPEndPoint) this.IPEndPoint;
                    if (!Equals(routerNode.OuterIpEndPoint.Address, ipEndPoint.Address))
                    {
                        Log.Warning($"kcp router syn ip is diff3: {routerNode.OuterIpEndPoint.Address} {ipEndPoint.Address}");
                    }

                    routerNode.KcpTransport = transport;

                    routerNode.LastRecvOuterTime = timeNow;

                    // 转发到内网, 带上客户端的地址
                    this.Cache.WriteTo(0, KcpProtocalType.SYN);
                    this.Cache.WriteTo(1, outerConn);
                    this.Cache.WriteTo(5, innerConn);
                    byte[] addressBytes = ipEndPoint.ToString().ToByteArray();
                    Array.Copy(addressBytes, 0, this.Cache, 9, addressBytes.Length);
                    Log.Info($"kcp router syn: {outerConn} {innerConn} {routerNode.InnerIpEndPoint} {routerNode.OuterIpEndPoint}");
                    this.InnerSocket.Send(this.Cache, 0, 9 + addressBytes.Length, routerNode.InnerIpEndPoint, ChannelType.Connect);
                    if (!routerNode.CheckOuterCount(timeNow))
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterTooManyPackets);
                    }

                    break;
                }
                case KcpProtocalType.FIN: // 断开
                {
                    // 长度!=13，不是DisConnect消息
                    if (messageLength != 13)
                    {
                        break;
                    }

                    uint outerConn = BitConverter.ToUInt32(this.Cache, 1);
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 5);

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router outer fin not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    // 比对innerConn
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"router node innerConn error: {innerConn} {outerConn} {routerNode.Status}");
                        break;
                    }
                    routerNode.KcpTransport = transport;

                    routerNode.LastRecvOuterTime = timeNow;
                    Log.Info($"kcp router outer fin: {outerConn} {innerConn} {routerNode.InnerIpEndPoint}");
                    this.InnerSocket.Send(this.Cache, 0, messageLength, routerNode.InnerIpEndPoint, ChannelType.Accept);

                    if (!routerNode.CheckOuterCount(timeNow))
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterTooManyPackets);
                    }

                    break;
                }
                case KcpProtocalType.MSG:
                {
                    // 长度<9，不是Msg消息
                    if (messageLength < 9)
                    {
                        break;
                    }

                    // 处理chanel
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 1); // remote
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 5); // local

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router msg not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    // 比对innerConn
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"router node innerConn error: {innerConn} {outerConn} {routerNode.Status}");
                        break;
                    }

                    if (routerNode.Status != RouterStatus.Msg)
                    {
                        Log.Warning($"router node status error: {innerConn} {outerConn} {routerNode.Status}");
                        break;
                    }

                    routerNode.KcpTransport = transport;

                    routerNode.LastRecvOuterTime = timeNow;

                    this.InnerSocket.Send(this.Cache, 0, messageLength, routerNode.InnerIpEndPoint, ChannelType.Connect);

                    if (!routerNode.CheckOuterCount(timeNow))
                    {
                        this.OnError(routerNode.Id, ErrorCode.ERR_KcpRouterTooManyPackets);
                    }

                    break;
                }
            }
        }

        private void RecvInnerHandler(int messageLength, long timeNow)
        {
            // 长度小于1，不是正常的消息
            if (messageLength < 1)
            {
                return;
            }

            // accept
            byte flag = this.Cache[0];
            switch (flag)
            {
                case KcpProtocalType.RouterReconnectACK:
                {
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 1);
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 5);
                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"router node error: {innerConn} {outerConn}");
                        break;
                    }

                    // 必须校验innerConn，防止伪造
                    if (innerConn != routerNode.InnerConn)
                    {
                        Log.Warning(
                            $"router node innerConn error: {innerConn} {routerNode.InnerConn} {outerConn} {routerNode.OuterConn} {routerNode.Status}");
                        break;
                    }

                    // 必须校验outerConn，防止伪造
                    if (outerConn != routerNode.OuterConn)
                    {
                        Log.Warning(
                            $"router node outerConn error: {innerConn} {routerNode.InnerConn} {outerConn} {routerNode.OuterConn} {routerNode.Status}");
                        break;
                    }

                    routerNode.Status = RouterStatus.Msg;

                    routerNode.LastRecvInnerTime = timeNow;

                    // 转发出去
                    this.Cache.WriteTo(0, KcpProtocalType.RouterReconnectACK);
                    this.Cache.WriteTo(1, routerNode.InnerConn);
                    this.Cache.WriteTo(5, routerNode.OuterConn);
                    Log.Info($"kcp router RouterAck: {outerConn} {innerConn} {routerNode.OuterIpEndPoint}");
                    routerNode.KcpTransport.Send(this.Cache, 0, 9, routerNode.OuterIpEndPoint, ChannelType.Accept);
                    break;
                }

                case KcpProtocalType.ACK:
                {
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 1); // remote
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 5); // local

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router ack not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    routerNode.Status = RouterStatus.Msg;

                    routerNode.InnerConn = innerConn;

                    routerNode.LastRecvInnerTime = timeNow;
                    // 转发出去
                    Log.Info($"kcp router ack: {outerConn} {innerConn} {routerNode.OuterIpEndPoint}");
                    routerNode.KcpTransport.Send(this.Cache, 0, messageLength, routerNode.OuterIpEndPoint, ChannelType.Accept);
                    break;
                }
                case KcpProtocalType.FIN: // 断开
                {
                    // 长度!=13，不是DisConnect消息
                    if (messageLength != 13)
                    {
                        break;
                    }

                    uint innerConn = BitConverter.ToUInt32(this.Cache, 1);
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 5);

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router inner fin not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    // 比对innerConn
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"router node innerConn error: {innerConn} {outerConn} {routerNode.Status}");
                        break;
                    }

                    routerNode.LastRecvInnerTime = timeNow;
                    Log.Info($"kcp router inner fin: {outerConn} {innerConn} {routerNode.OuterIpEndPoint}");
                    routerNode.KcpTransport.Send(this.Cache, 0, messageLength, routerNode.OuterIpEndPoint, ChannelType.Accept);

                    break;
                }
                case KcpProtocalType.MSG:
                {
                    // 长度<9，不是Msg消息
                    if (messageLength < 9)
                    {
                        break;
                    }

                    // 处理chanel
                    uint innerConn = BitConverter.ToUInt32(this.Cache, 1); // remote
                    uint outerConn = BitConverter.ToUInt32(this.Cache, 5); // local

                    RouterNode routerNode = this.GetChild<RouterNode>(outerConn);
                    if (routerNode == null)
                    {
                        Log.Warning($"kcp router inner msg not found outer nodes: {outerConn} {innerConn}");
                        break;
                    }

                    // 比对innerConn
                    if (routerNode.InnerConn != innerConn)
                    {
                        Log.Warning($"router node innerConn error: {innerConn} {outerConn} {routerNode.Status}");
                        break;
                    }

                    if (routerNode.Status != RouterStatus.Msg)
                    {
                        Log.Warning($"router node status is not msg: {routerNode.Status}");
                        break;
                    }

                    routerNode.LastRecvInnerTime = timeNow;
                    routerNode.KcpTransport.Send(this.Cache, 0, messageLength, routerNode.OuterIpEndPoint, ChannelType.Accept);
                    break;
                }
            }
        }

        private RouterNode New(string innerAddress, uint outerConn, uint innerConn, uint connectId, IPEndPoint outerIpEndPoint)
        {
            RouterNode routerNode = this.AddChildWithId<RouterNode>(outerConn);
            routerNode.InnerConn = innerConn;
            routerNode.ConnectId = connectId;
            routerNode.InnerIpEndPoint = NetworkHelper.ToIPEndPoint(innerAddress);
            routerNode.OuterIpEndPoint = outerIpEndPoint;
            routerNode.InnerAddress = innerAddress;
            routerNode.LastRecvInnerTime = TimeInfo.Instance.ClientNow();

            this.checkTimeout.Enqueue(outerConn);

            routerNode.Status = RouterStatus.Sync;

            Log.Info($"router new: outerConn: {outerConn} innerConn: {innerConn} {outerIpEndPoint}");

            return routerNode;
        }

        public void OnError(long id, int error)
        {
            RouterNode routerNode = this.GetChild<RouterNode>(id);
            if (routerNode == null)
            {
                return;
            }

            Log.Info($"router node remove: {routerNode.OuterConn} {routerNode.InnerConn} {error}");
            this.Remove(id);
        }

        private void Remove(long id)
        {
            RouterNode routerNode = this.GetChild<RouterNode>(id);
            if (routerNode == null)
            {
                return;
            }

            Log.Info($"router remove: {routerNode.Id} outerConn: {routerNode.OuterConn} innerConn: {routerNode.InnerConn}");

            routerNode.Dispose();
        }

        public class RouterComponent_System_Net_IPEndPoint_string_AwakeSystem: AwakeSystem<RouterComponent, System.Net.IPEndPoint, string>
        {
            protected override void Awake(RouterComponent self, System.Net.IPEndPoint outerAddress, string innerIP)
            {
                self.Awake(outerAddress, innerIP);
            }
        }

        public class RouterComponent_DestroySystem: DestroySystem<RouterComponent>
        {
            protected override void Destroy(RouterComponent self)
            {
                self.Destroy();
            }
        }

        public class RouterComponent_UpdateSystem: UpdateSystem<RouterComponent>
        {
            protected override void Update(RouterComponent self)
            {
                self.Update();
            }
        }
    }
}