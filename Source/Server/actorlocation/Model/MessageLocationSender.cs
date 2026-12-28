using System.IO;
using System;

namespace Lemon.Server
{
    // 知道对方的Id，使用这个类发actor消息
    public partial class MessageLocationSender: Entity, IAwake, IDestroy
    {
        public ActorId ActorId;

        // 最近接收或者发送消息的时间
        public long LastSendOrRecvTime;

        public void Awake()
        {
            this.LastSendOrRecvTime = TimeInfo.Instance.ServerNow();
            this.ActorId = default;
        }

        public void Destroy()
        {
            Log.Debug($"actor location remove: {this.Id}");
            this.LastSendOrRecvTime = 0;
            this.ActorId = default;
        }


    }
}