using System;
using System.IO;
using Cysharp.Threading.Tasks;

namespace Lemon
{
    // 知道对方的instanceId，使用这个类发actor消息
    public readonly struct MessageSenderStruct
    {
        public ActorId ActorId { get; }
        
        public Type RequestType { get; }
        
        private readonly UniTaskCompletionSource<IResponse> tcs;

        public bool NeedException { get; }
        
        public MessageSenderStruct(ActorId actorId, Type requestType, bool needException)
        {
            this.ActorId = actorId;
            
            this.RequestType = requestType;
            
            this.tcs = new UniTaskCompletionSource<IResponse>();
            this.NeedException = needException;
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

        public void Run(IResponse response)
        {
            if (response.Error == ErrorCode.ERR_MessageTimeout)
            {
                this.SetException(new RpcException(response.Error, $"Rpc error: request, 注意Actor消息超时，请注意查看是否死锁或者没有reply: actorId: {this.ActorId} {this.RequestType.FullName}, response: {response}"));
                return;
            }

            if (this.NeedException && ErrorCode.IsRpcNeedThrowException(response.Error))
            {
                this.SetException(new RpcException(response.Error, $"Rpc error: actorId: {this.ActorId} request: {this.RequestType.FullName}, response: {response}"));
                return;
            }

            this.SetResult(response);
        }
    }
}