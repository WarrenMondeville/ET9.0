using System;
using System.Collections.Generic;

namespace ET
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class ProcessInnerSender: Entity, IAwake, IDestroy, IUpdate
    {
        public const long TIMEOUT_TIME = 40 * 1000;
        
        public int RpcId;

        public readonly Dictionary<int, MessageSenderStruct> requestCallback = new();
        
        public readonly List<MessageInfo> list = new();

        private void Destroy()
        {
            Fiber fiber = this.Fiber();
            MessageQueue.Instance.RemoveQueue(fiber.Id);
        }

        private void Awake()
        {
            Fiber fiber = this.Fiber();
            MessageQueue.Instance.AddQueue(fiber.Id);
        }

        private void Update()
        {
            this.list.Clear();
            Fiber fiber = this.Fiber();
            MessageQueue.Instance.Fetch(fiber.Id, 1000, this.list);

            foreach (MessageInfo actorMessageInfo in this.list)
            {
                this.HandleMessage(fiber, actorMessageInfo);
            }
        }

        private void HandleMessage(Fiber fiber, in MessageInfo messageInfo)
        {
            if (messageInfo.MessageObject is IResponse response)
            {
                this.HandleIActorResponse(response);
                return;
            }

            ActorId actorId = messageInfo.ActorId;
            MessageObject message = messageInfo.MessageObject;

            Entity entity = this.Fiber().Mailboxes.Get(actorId.InstanceId);
            MailBoxComponent mailBoxComponent = entity as MailBoxComponent;
            if (mailBoxComponent == null)
            {
                Log.Warning($"actor not found mailbox, from: {actorId} current: {fiber.Address} {message}");
                if (message is IRequest request)
                {
                    IResponse resp = MessageHelper.CreateResponse(request.GetType(), request.RpcId, ErrorCode.ERR_NotFoundActor);
                    this.Reply(actorId.Address, resp);
                }
                return;
            }
            mailBoxComponent.Add(actorId.Address, message);
        }

        private void HandleIActorResponse(IResponse response)
        {
            if (!this.requestCallback.Remove(response.RpcId, out MessageSenderStruct actorMessageSender))
            {
                return;
            }
            actorMessageSender.Run(response);
        }

        public void Reply(Address fromAddress, IResponse message)
        {
            this.SendInner(new ActorId(fromAddress, 0), (MessageObject)message);
        }

        public void Send(ActorId actorId, IMessage message)
        {
            this.SendInner(actorId, (MessageObject)message);
        }

        private bool SendInner(ActorId actorId, MessageObject message)
        {
            Fiber fiber = this.Fiber();

            // 如果发向同一个进程，则扔到消息队列中
            if (actorId.Process != fiber.Process)
            {
                throw new Exception($"actor inner process diff: {actorId.Process} {fiber.Process}");
            }

            return MessageQueue.Instance.Send(fiber.Address, actorId, message);
        }

        private int GetRpcId()
        {
            return ++this.RpcId;
        }

        public async ETTask<IResponse> Call(ActorId actorId, IRequest request, bool needException = true)
        {
            int rpcId = this.GetRpcId();
            request.RpcId = rpcId;

            if (actorId == default)
            {
                throw new Exception($"actor id is 0: {request}");
            }

            Fiber fiber = this.Fiber();
            if (fiber.Process != actorId.Process)
            {
                throw new Exception($"actor inner process diff: {actorId.Process} {fiber.Process}");
            }

            Type requestType = request.GetType();

            IResponse response;
            if (!this.SendInner(actorId, (MessageObject)request))  // 纤程不存在
            {
                response = MessageHelper.CreateResponse(requestType, rpcId, ErrorCode.ERR_NotFoundActor);
                return response;
            }

            MessageSenderStruct messageSenderStruct = new(actorId, requestType, needException);
            this.requestCallback.Add(rpcId, messageSenderStruct);

            async ETTask Timeout()
            {
                await fiber.Root.GetComponent<TimerComponent>().WaitAsync(ProcessInnerSender.TIMEOUT_TIME);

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

            response = await messageSenderStruct.Wait();

            long endTime = TimeInfo.Instance.ServerFrameTime();

            long costTime = endTime - beginTime;
            if (costTime > 200)
            {
                Log.Warning($"actor rpc time > 200: {costTime} {requestType.FullName}");
            }

            return response;
        }

        public class ProcessInnerSender_DestroySystem: DestroySystem<ProcessInnerSender>
        {
            protected override void Destroy(ProcessInnerSender self)
            {
                self.Destroy();
            }
        }

        public class ProcessInnerSender_AwakeSystem: AwakeSystem<ProcessInnerSender>
        {
            protected override void Awake(ProcessInnerSender self)
            {
                self.Awake();
            }
        }

        public class ProcessInnerSender_UpdateSystem: UpdateSystem<ProcessInnerSender>
        {
            protected override void Update(ProcessInnerSender self)
            {
                self.Update();
            }
        }

    }
}