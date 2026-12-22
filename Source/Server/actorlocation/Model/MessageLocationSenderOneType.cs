using MongoDB.Bson;
using System.IO;
using System;
namespace ET.Server
{
    
    [EnableMethod]
    [FriendOf(typeof(MessageLocationSender))]
    [ChildOf(typeof(MessageLocationSenderComponent))]
    public partial class MessageLocationSenderOneType: Entity, IAwake, IDestroy
    {
        public const long TIMEOUT_TIME = 60 * 1000;

        public long CheckTimer;

                [Invoke(TimerInvokeType.MessageLocationSenderChecker)]
                public class MessageLocationSenderChecker: ATimer<MessageLocationSenderOneType>
                {
                    protected override void Run(MessageLocationSenderOneType self)
                    {
                        try
                        {
                            self.Check();
                        }
                        catch (Exception e)
                        {
                            Log.Error($"move timer error: {self.Id}\n{e}");
                        }
                    }
                }

        private void Awake()
        {
            // 每10s扫描一次过期的actorproxy进行回收,过期时间是2分钟
            // 可能由于bug或者进程挂掉，导致ActorLocationSender发送的消息没有确认，结果无法自动删除，每一分钟清理一次这种ActorLocationSender
            this.CheckTimer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(10 * 1000, TimerInvokeType.MessageLocationSenderChecker, this);
        }

        private void Destroy()
        {
            this.Root().GetComponent<TimerComponent>()?.Remove(ref this.CheckTimer);
        }

        private void Check()
        {
            using ListComponent<long> list = ListComponent<long>.Create();

            long timeNow = TimeInfo.Instance.ServerNow();
            foreach ((long key, Entity value) in this.Children)
            {
                MessageLocationSender messageLocationMessageSender = (MessageLocationSender) value;

                if (timeNow > messageLocationMessageSender.LastSendOrRecvTime + MessageLocationSenderOneType.TIMEOUT_TIME)
                {
                    list.Add(key);
                }
            }

            foreach (long id in list)
            {
                this.Remove(id);
            }
        }

        private MessageLocationSender GetOrCreate(long id)
        {
            if (id == 0)
            {
                throw new Exception($"actor id is 0");
            }

            if (this.Children.TryGetValue(id, out Entity actorLocationSender))
            {
                return (MessageLocationSender) actorLocationSender;
            }

            actorLocationSender = this.AddChildWithId<MessageLocationSender>(id);
            return (MessageLocationSender) actorLocationSender;
        }

        // 有需要主动删除actorMessageSender的需求，比如断线重连，玩家登录了不同的Gate，这时候需要通知map删掉之前的actorMessageSender
        // 然后重新创建新的，重新请求新的ActorId
        public void Remove(long id)
        {
            if (!this.Children.TryGetValue(id, out Entity actorMessageSender))
            {
                return;
            }

            actorMessageSender.Dispose();
        }

        // 发给不会改变位置的actorlocation用这个，这种actor消息不会阻塞发送队列，性能更高
        // 发送过去找不到actor不会重试,用此方法，你得保证actor提前注册好了location
        public void Send(long entityId, IMessage message)
        {
            this.SendInner(entityId, message).NoContext();
        }

        private async ETTask SendInner(long entityId, IMessage message)
        {
            MessageLocationSender messageLocationSender = this.GetOrCreate(entityId);

            Scene root = this.Root();

            long instanceId = messageLocationSender.InstanceId;

            using (await root.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.MessageLocationSender, entityId))
            {
                if (messageLocationSender.InstanceId != instanceId)
                {
                    throw new RpcException(ErrorCode.ERR_MessageTimeout, $"{message}");
                }

                if (messageLocationSender.ActorId == default)
                {
                    messageLocationSender.ActorId = await root.GetComponent<LocationProxyComponent>().Get((int)this.Id, messageLocationSender.Id);
                    if (messageLocationSender.InstanceId != instanceId)
                    {
                        throw new RpcException(ErrorCode.ERR_ActorLocationSenderTimeout2, $"{message}");
                    }
                }

                messageLocationSender.LastSendOrRecvTime = TimeInfo.Instance.ServerNow();
                root.GetComponent<MessageSender>().Send(messageLocationSender.ActorId, message);
            }
        }

        // 发给不会改变位置的actorlocation用这个，这种actor消息不会阻塞发送队列，性能更高，发送过去找不到actor不会重试
        // 发送过去找不到actor不会重试,用此方法，你得保证actor提前注册好了location
        public async ETTask<IResponse> Call(long entityId, IRequest request)
        {
            MessageLocationSender messageLocationSender = this.GetOrCreate(entityId);

            Scene root = this.Root();

            long instanceId = messageLocationSender.InstanceId;

            using (await root.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.MessageLocationSender, entityId))
            {
                if (messageLocationSender.InstanceId != instanceId)
                {
                    throw new RpcException(ErrorCode.ERR_MessageTimeout, $"{request}");
                }

                if (messageLocationSender.ActorId == default)
                {
                    messageLocationSender.ActorId = await root.GetComponent<LocationProxyComponent>().Get((int)this.Id, messageLocationSender.Id);
                    if (messageLocationSender.InstanceId != instanceId)
                    {
                        throw new RpcException(ErrorCode.ERR_ActorLocationSenderTimeout2, $"{request}");
                    }
                }
            }

            messageLocationSender.LastSendOrRecvTime = TimeInfo.Instance.ServerNow();
            return await root.GetComponent<MessageSender>().Call(messageLocationSender.ActorId, request);
        }

        public void Send(long entityId, ILocationMessage message)
        {
            this.Call(entityId, message).NoContext();
        }

        public async ETTask<IResponse> Call(long entityId, ILocationRequest iRequest)
        {
            MessageLocationSender messageLocationSender = this.GetOrCreate(entityId);

            Scene root = this.Root();
            Type iRequestType = iRequest.GetType();
            long actorLocationSenderInstanceId = messageLocationSender.InstanceId;
            using (await root.GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.MessageLocationSender, entityId))
            {
                if (messageLocationSender.InstanceId != actorLocationSenderInstanceId)
                {
                    throw new RpcException(ErrorCode.ERR_NotFoundActor, $"{iRequest}");
                }

                try
                {
                    return await this.CallInner(messageLocationSender, iRequest);
                }
                catch (RpcException)
                {
                    this.Remove(messageLocationSender.Id);
                    throw;
                }
                catch (Exception e)
                {
                    this.Remove(messageLocationSender.Id);
                    throw new Exception($"{iRequestType.FullName}", e);
                }
            }
        }

        private async ETTask<IResponse> CallInner(MessageLocationSender messageLocationSender, IRequest iRequest)
        {
            int failTimes = 0;
            long instanceId = messageLocationSender.InstanceId;
            messageLocationSender.LastSendOrRecvTime = TimeInfo.Instance.ServerNow();

            Scene root = this.Root();

            Type requestType = iRequest.GetType();
            while (true)
            {
                if (messageLocationSender.ActorId == default)
                {
                    messageLocationSender.ActorId = await root.GetComponent<LocationProxyComponent>().Get((int)this.Id, messageLocationSender.Id);
                    if (messageLocationSender.InstanceId != instanceId)
                    {
                        throw new RpcException(ErrorCode.ERR_ActorLocationSenderTimeout2, $"{iRequest}");
                    }
                }

                if (messageLocationSender.ActorId == default)
                {
                    return MessageHelper.CreateResponse(requestType, 0, ErrorCode.ERR_NotFoundActor);
                }
                IResponse response = await root.GetComponent<MessageSender>().Call(messageLocationSender.ActorId, iRequest, needException: false);

                if (messageLocationSender.InstanceId != instanceId)
                {
                    throw new RpcException(ErrorCode.ERR_ActorLocationSenderTimeout3, $"{requestType.FullName}");
                }

                switch (response.Error)
                {
                    case ErrorCode.ERR_NotFoundActor:
                    {
                        // 如果没找到Actor,重试
                        ++failTimes;
                        if (failTimes > 20)
                        {
                            Log.Debug($"actor send message fail, actorid: {messageLocationSender.Id} {requestType.FullName}");

                            // 这里删除actor，后面等待发送的消息会判断InstanceId，InstanceId不一致返回ERR_NotFoundActor
                            this.Remove(messageLocationSender.Id);
                            return response;
                        }

                        // 等待0.5s再发送
                        await root.GetComponent<TimerComponent>().WaitAsync(500);
                        if (messageLocationSender.InstanceId != instanceId)
                        {
                            throw new RpcException(ErrorCode.ERR_ActorLocationSenderTimeout4, $"{requestType.FullName}");
                        }

                        messageLocationSender.ActorId = default;
                        continue;
                    }
                    case ErrorCode.ERR_MessageTimeout:
                    {
                        throw new RpcException(response.Error, $"{requestType.FullName}");
                    }
                }

                if (ErrorCode.IsRpcNeedThrowException(response.Error))
                {
                    throw new RpcException(response.Error, $"Message: {response.Message} Request: {requestType.FullName}");
                }

                return response;
            }
        }

        public class MessageLocationSenderOneType_AwakeSystem: AwakeSystem<MessageLocationSenderOneType>
        {
            protected override void Awake(MessageLocationSenderOneType self)
            {
                self.Awake();
            }
        }

        public class MessageLocationSenderOneType_DestroySystem: DestroySystem<MessageLocationSenderOneType>
        {
            protected override void Destroy(MessageLocationSenderOneType self)
            {
                self.Destroy();
            }
        }
    }
    
    
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class MessageLocationSenderComponent: Entity, IAwake
    {
        public long CheckTimer;

        private void Awake()
        {
        }

        public MessageLocationSenderOneType Get(int locationType)
        {
            MessageLocationSenderOneType messageLocationSenderOneType = this.GetChild<MessageLocationSenderOneType>(locationType);
            if (messageLocationSenderOneType != null)
            {
                return messageLocationSenderOneType;
            }

            messageLocationSenderOneType = this.AddChildWithId<MessageLocationSenderOneType>(locationType);
            return messageLocationSenderOneType;
        }

        public class MessageLocationSenderComponent_AwakeSystem: AwakeSystem<MessageLocationSenderComponent>
        {
            protected override void Awake(MessageLocationSenderComponent self)
            {
                self.Awake();
            }
        }
    }
}