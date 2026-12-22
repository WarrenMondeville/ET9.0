using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace ET
{
    public readonly struct RpcInfo
    {
        public Type RequestType { get; }
        
        private readonly ETTask<IResponse> tcs;

        public RpcInfo(Type requestType)
        {
            this.RequestType = requestType;
            
            this.tcs = ETTask<IResponse>.Create(true);
        }

        public void SetResult(IResponse response)
        {
            this.tcs.SetResult(response);
        }

        public void SetException(Exception exception)
        {
            this.tcs.SetException(exception);
        }

        public async ETTask<IResponse> Wait()
        {
            return await this.tcs;
        }
    }

    [EnableMethod]
    [ChildOf]
    public sealed partial class Session: Entity, IAwake<AService>, IDestroy
    {
        public AService AService { get; set; }
        
        public int RpcId
        {
            get;
            set;
        }

        public readonly Dictionary<int, RpcInfo> requestCallbacks = new();
        
        public long LastRecvTime
        {
            get;
            set;
        }

        public long LastSendTime
        {
            get;
            set;
        }

        public int Error
        {
            get;
            set;
        }

        public IPEndPoint RemoteAddress
        {
            get;
            set;
        }

        private void Awake(AService aService)
        {
            this.AService = aService;
            long timeNow = TimeInfo.Instance.ClientNow();
            this.LastRecvTime = timeNow;
            this.LastSendTime = timeNow;

            this.requestCallbacks.Clear();

            Log.Info($"session create: zone: {this.Zone()} id: {this.Id} {timeNow} ");
        }

        private void Destroy()
        {
            this.AService.Remove(this.Id, this.Error);

            foreach (RpcInfo responseCallback in this.requestCallbacks.Values.ToArray())
            {
                responseCallback.SetException(new RpcException(this.Error, $"session dispose: {this.Id} {this.RemoteAddress}"));
            }

            Log.Info($"session dispose: {this.RemoteAddress} id: {this.Id} ErrorCode: {this.Error}, please see ErrorCode.cs! {TimeInfo.Instance.ClientNow()}");

            this.requestCallbacks.Clear();
        }

        public void OnResponse(IResponse response)
        {
            if (!this.requestCallbacks.Remove(response.RpcId, out RpcInfo action))
            {
                return;
            }
            action.SetResult(response);
        }

        public async ETTask<IResponse> Call(IRequest request)
        {
            int rpcId = ++this.RpcId;
            RpcInfo rpcInfo = new(request.GetType());
            this.requestCallbacks[rpcId] = rpcInfo;

            request.RpcId = rpcId;

            this.Send(request);

            void CancelAction()
            {
                if (!this.requestCallbacks.Remove(rpcId, out RpcInfo action))
                {
                    return;
                }

                Type responseType = OpcodeType.Instance.GetResponseType(action.RequestType);
                IResponse response = (IResponse) Activator.CreateInstance(responseType);
                response.Error = ErrorCode.ERR_Cancel;
                action.SetResult(response);
            }

            ETCancellationToken cancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();
            IResponse ret;
            try
            {
                cancellationToken?.Add(CancelAction);
                ret = await rpcInfo.Wait();
            }
            finally
            {
                cancellationToken?.Remove(CancelAction);
            }
            return ret;
        }

        public async ETTask<IResponse> Call(IRequest request, int timeout)
        {
            return await this.Call(request).TimeoutAsync(timeout);
        }

        public void Send(IMessage message)
        {
            this.Send(default, message);
        }

        public void Send(ActorId actorId, IMessage message)
        {
            this.LastSendTime = TimeInfo.Instance.ClientNow();
            LogMsg.Instance.Debug(this.Fiber(), message);

            (ushort opcode, MemoryBuffer memoryBuffer) = MessageSerializeHelper.ToMemoryBuffer(this.AService, actorId, message);
            this.AService.Send(this.Id, memoryBuffer);
        }

        public class Session_ET_AService_AwakeSystem: AwakeSystem<Session, ET.AService>
        {
            protected override void Awake(Session self, ET.AService aService)
            {
                self.Awake(aService);
            }
        }

        public class Session_DestroySystem: DestroySystem<Session>
        {
            protected override void Destroy(Session self)
            {
                self.Destroy();
            }
        }

    }
}