using System;
using System.Collections.Generic;
using System.Net;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class ProcessOuterSender: Entity, IAwake<IPEndPoint>, IUpdate, IDestroy
    {
        public const long TIMEOUT_TIME = 40 * 1000;
        
        public int RpcId;

        public readonly Dictionary<int, MessageSenderStruct> requestCallback = new();
        
        public AService AService;
        
        public NetworkProtocol InnerProtocol = NetworkProtocol.KCP;

        private void Awake(IPEndPoint address)
        {
            switch (this.InnerProtocol)
            {
                case NetworkProtocol.TCP:
                {
                    this.AService = new TService(address, ServiceType.Inner);
                    break;
                }
                case NetworkProtocol.KCP:
                {
                    this.AService = new KService(new UdpTransport(address), ServiceType.Inner);
                    break;
                }
            }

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

        private void OnRead(long channelId, MemoryBuffer memoryBuffer)
        {
            Session session = this.GetChild<Session>(channelId);
            if (session == null)
            {
                return;
            }

            session.LastRecvTime = TimeInfo.Instance.ClientFrameTime();

            (ActorId actorId, object message) = MessageSerializeHelper.ToMessage(this.AService, memoryBuffer);
            this.AService.Recycle(memoryBuffer);

            if (message is IResponse response)
            {
                this.HandleIActorResponse(response);
                return;
            }

            Fiber fiber = this.Fiber();
            int fromProcess = actorId.Process;
            actorId.Process = fiber.Process;

            switch (message)
            {
                case ILocationRequest:
                case IRequest:
                {
                    CallInner().NoContext();
                    break;

                    async ETTask CallInner()
                    {
                        IRequest req = (IRequest)message;
                        int rpcId = req.RpcId;
                        // 注意这里都不能抛异常，因为这里只是中转消息
                        IResponse res = await fiber.Root.GetComponent<ProcessInnerSender>().Call(actorId, req, false);
                        // 注意这里的response会在该协程执行完之后由ProcessInnerSender dispose。
                        actorId.Process = fromProcess;
                        res.RpcId = rpcId;
                        this.Send(actorId, res);
                        ((MessageObject)res).Dispose();
                    }
                }
                default:
                {
                    fiber.Root.GetComponent<ProcessInnerSender>().Send(actorId, (IMessage)message);
                    break;
                }
            }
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
            //session.AddComponent<SessionIdleCheckerComponent, int, int, int>(NetThreadComponent.checkInteral, NetThreadComponent.recvMaxIdleTime, NetThreadComponent.sendMaxIdleTime);
        }

        private Session CreateInner(long channelId, IPEndPoint ipEndPoint)
        {
            Session session = this.AddChildWithId<Session, AService>(channelId, this.AService);
            session.RemoteAddress = ipEndPoint;
            this.AService.Create(channelId, session.RemoteAddress);

            //session.AddComponent<InnerPingComponent>();
            //session.AddComponent<SessionIdleCheckerComponent, int, int, int>(NetThreadComponent.checkInteral, NetThreadComponent.recvMaxIdleTime, NetThreadComponent.sendMaxIdleTime);

            return session;
        }

        // 内网actor session，channelId是进程号
        private Session Get(long channelId)
        {
            Session session = this.GetChild<Session>(channelId);
            if (session != null)
            {
                return session;
            }

            IPEndPoint ipEndPoint = StartProcessConfigCategory.Instance.Get((int) channelId).IPEndPoint;
            session = this.CreateInner(channelId, ipEndPoint);
            return session;
        }

        private void HandleIActorResponse(IResponse response)
        {
            if (!this.requestCallback.Remove(response.RpcId, out MessageSenderStruct actorMessageSender))
            {
                return;
            }
            actorMessageSender.Run(response);
        }

        public void Send(ActorId actorId, IMessage message)
        {
            this.SendInner(actorId, message as MessageObject);
        }

        private void SendInner(ActorId actorId, MessageObject message)
        {
            if (actorId == default)
            {
                throw new Exception($"actor id is 0: {message}");
            }

            Fiber fiber = this.Fiber();
            // 如果发向同一个进程，则报错
            if (actorId.Process == fiber.Process)
            {
                throw new Exception($"actor is the same process: {fiber.Process} {actorId.Process}");
            }

            StartProcessConfig startProcessConfig = StartProcessConfigCategory.Instance.Get(actorId.Process);
            Session session = this.Get(startProcessConfig.Id);
            actorId.Process = fiber.Process;
            session.Send(actorId, message);
        }

        private int GetRpcId()
        {
            return ++this.RpcId;
        }

        public async ETTask<IResponse> Call(ActorId actorId, IRequest iRequest, bool needException = true)
        {
            if (actorId == default)
            {
                throw new Exception($"actor id is 0: {iRequest}");
            }
            Fiber fiber = this.Fiber();

            int rpcId = this.GetRpcId();

            iRequest.RpcId = rpcId;

            Type requestType = iRequest.GetType();
            MessageSenderStruct messageSenderStruct = new(actorId, requestType, needException);
            this.requestCallback.Add(rpcId, messageSenderStruct);

            this.SendInner(actorId, iRequest as MessageObject);

            async ETTask Timeout()
            {
                await fiber.Root.GetComponent<TimerComponent>().WaitAsync(ProcessOuterSender.TIMEOUT_TIME);
                if (!this.requestCallback.Remove(rpcId, out MessageSenderStruct action))
                {
                    return;
                }

                if (needException)
                {
                    action.SetException(new Exception($"actor sender timeout: {requestType.FullName}"));
                }
                else
                {
                    IResponse response = MessageHelper.CreateResponse(requestType, rpcId, ErrorCode.ERR_Timeout);
                    action.SetResult(response);
                }
            }

            Timeout().NoContext();

            long beginTime = TimeInfo.Instance.ServerFrameTime();

            IResponse response = await messageSenderStruct.Wait();

            long endTime = TimeInfo.Instance.ServerFrameTime();

            long costTime = endTime - beginTime;
            if (costTime > 200)
            {
                Log.Warning($"actor rpc time > 200: {costTime} {requestType.FullName}");
            }

            return response;
        }

        public class ProcessOuterSender_System_Net_IPEndPoint_AwakeSystem: AwakeSystem<ProcessOuterSender, System.Net.IPEndPoint>
        {
            protected override void Awake(ProcessOuterSender self, System.Net.IPEndPoint address)
            {
                self.Awake(address);
            }
        }

        public class ProcessOuterSender_UpdateSystem: UpdateSystem<ProcessOuterSender>
        {
            protected override void Update(ProcessOuterSender self)
            {
                self.Update();
            }
        }

        public class ProcessOuterSender_DestroySystem: DestroySystem<ProcessOuterSender>
        {
            protected override void Destroy(ProcessOuterSender self)
            {
                self.Destroy();
            }
        }
    }
}