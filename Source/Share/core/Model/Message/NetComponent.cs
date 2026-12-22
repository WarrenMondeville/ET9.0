using System.Net;
using System.Net.Sockets;
using System;

namespace ET
{
    public struct NetComponentOnRead
    {
        public Session Session;
        public object Message;
    }
    
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class NetComponent: Entity, IAwake<IKcpTransport>, IDestroy, IUpdate
    {
        public AService AService { get; set; }

        private void Awake(IKcpTransport kcpTransport)
        {
            this.AService = new KService(kcpTransport, ServiceType.Outer);
            this.AService.AcceptCallback = this.OnAccept;
            this.AService.ReadCallback = this.OnRead;
            this.AService.ErrorCallback = this.OnError;
        }

        private void Update()
        {
            this.AService.Update();
        }

        private void Destroy()
        {
            this.AService.Dispose();
        }

        private void OnError(long channelId, int error)
        {
            Session session = this.GetChild<Session>(channelId);
            if (session == null)
            {
                return;
            }

            session.Error = error;
            session.Dispose();
        }

        // 这个channelId是由CreateAcceptChannelId生成的
        private void OnAccept(long channelId, IPEndPoint ipEndPoint)
        {
            Session session = this.AddChildWithId<Session, AService>(channelId, this.AService);
            session.RemoteAddress = ipEndPoint;

            // 挂上这个组件，5秒就会删除session，所以客户端验证完成要删除这个组件。该组件的作用就是防止外挂一直连接不发消息也不进行权限验证
            session.AddComponent<SessionAcceptTimeoutComponent>();
            // 客户端连接，2秒检查一次recv消息，10秒没有消息则断开
            session.AddComponent<SessionIdleCheckerComponent>();
        }

        private void OnRead(long channelId, MemoryBuffer memoryBuffer)
        {
            Session session = this.GetChild<Session>(channelId);
            if (session == null)
            {
                return;
            }
            session.LastRecvTime = TimeInfo.Instance.ClientNow();

            (ActorId _, object message) = MessageSerializeHelper.ToMessage(this.AService, memoryBuffer);
            this.AService.Recycle(memoryBuffer);

            LogMsg.Instance.Debug(this.Fiber(), message);

            EventSystem.Instance.Invoke(this.IScene.SceneType, new NetComponentOnRead() {Session = session, Message = message});
        }

        public Session Create(IPEndPoint realIPEndPoint)
        {
            long channelId = NetServices.Instance.CreateConnectChannelId();
            Session session = this.AddChildWithId<Session, AService>(channelId, this.AService);
            session.RemoteAddress = realIPEndPoint;
            session.AddComponent<SessionIdleCheckerComponent>();

            this.AService.Create(session.Id, session.RemoteAddress);

            return session;
        }

        public Session Create(IPEndPoint routerIPEndPoint, IPEndPoint realIPEndPoint, uint localConn)
        {
            long channelId = localConn;
            Session session = this.AddChildWithId<Session, AService>(channelId, this.AService);
            session.RemoteAddress = realIPEndPoint;
            session.AddComponent<SessionIdleCheckerComponent>();
            this.AService.Create(session.Id, routerIPEndPoint);
            return session;
        }

        public class NetComponent_ET_IKcpTransport_AwakeSystem: AwakeSystem<NetComponent, ET.IKcpTransport>
        {
            protected override void Awake(NetComponent self, ET.IKcpTransport kcpTransport)
            {
                self.Awake(kcpTransport);
            }
        }

        public class NetComponent_UpdateSystem: UpdateSystem<NetComponent>
        {
            protected override void Update(NetComponent self)
            {
                self.Update();
            }
        }

        public class NetComponent_DestroySystem: DestroySystem<NetComponent>
        {
            protected override void Destroy(NetComponent self)
            {
                self.Destroy();
            }
        }

    }
}