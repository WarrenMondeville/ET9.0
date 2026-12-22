using System.IO;
using System;

namespace ET.Server
{
    // 知道对方的Id，使用这个类发actor消息
    [EnableMethod]
    [ChildOf(typeof(MessageLocationSenderOneType))]
    public partial class MessageLocationSender: Entity, IAwake, IDestroy
    {
        public ActorId ActorId;

        // 最近接收或者发送消息的时间
        public long LastSendOrRecvTime;

        private void Awake()
        {
            this.LastSendOrRecvTime = TimeInfo.Instance.ServerNow();
            this.ActorId = default;
        }

        private void Destroy()
        {
            Log.Debug($"actor location remove: {this.Id}");
            this.LastSendOrRecvTime = 0;
            this.ActorId = default;
        }

        public class MessageLocationSender_AwakeSystem: AwakeSystem<MessageLocationSender>
        {
            protected override void Awake(MessageLocationSender self)
            {
                self.Awake();
            }
        }

        public class MessageLocationSender_DestroySystem: DestroySystem<MessageLocationSender>
        {
            protected override void Destroy(MessageLocationSender self)
            {
                self.Destroy();
            }
        }
    }
}