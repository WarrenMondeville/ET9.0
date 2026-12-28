using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lemon
{
    public readonly struct RpcInfo
    {
        public Type RequestType { get; }
        
        private readonly UniTaskCompletionSource<IResponse> tcs;

        public RpcInfo(Type requestType)
        {
            this.RequestType = requestType;
            
            this.tcs = new UniTaskCompletionSource<IResponse>();
        }

        public void SetResult(IResponse response)
        {
            this.tcs.TrySetResult(response);
        }

        public void SetException(Exception exception)
        {
            this.tcs.TrySetException(exception);
        }

        public UniTask<IResponse> Wait()
        {
            return this.tcs.Task;
        }
    }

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

        public void Awake(AService aService)
        {
            this.AService = aService;
            long timeNow = TimeInfo.Instance.ClientNow();
            this.LastRecvTime = timeNow;
            this.LastSendTime = timeNow;

            this.requestCallbacks.Clear();

            Log.Info($"session create: zone: {this.Zone()} id: {this.Id} {timeNow} ");
        }

        public void Destroy()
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

        public async UniTask<IResponse> Call(IRequest request)
        {
            return await this.Call(request, CancellationToken.None);
        }

        private async UniTask<IResponse> Call(IRequest request, CancellationToken cancellationToken)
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

            CancellationTokenRegistration registration = cancellationToken.Register(CancelAction);
            IResponse ret;
            try
            {
                ret = await rpcInfo.Wait();
            }
            finally
            {
                registration.Dispose();
            }
            return ret;
        }

        public async UniTask<IResponse> Call(IRequest request, int timeout)
        {
            CancellationTokenSource cts = new();
            CancellationToken token = cts.Token;

            async UniTask TimeoutAsync()
            {
                if (timeout <= 0)
                {
                    return;
                }

                await Fiber.Instance.Root.GetNode<TimerNode>().WaitAsync(timeout);
                if (token.IsCancellationRequested)
                {
                    return;
                }
                cts.Cancel();
            }

            TimeoutAsync().Forget();
            try
            {
                return await this.Call(request, token);
            }
            finally
            {
                cts.Cancel();
                cts.Dispose();
            }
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



    }
}