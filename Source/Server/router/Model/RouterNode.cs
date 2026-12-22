using System.Net;

namespace ET.Server
{
    public enum RouterStatus
    {
        Sync,
        Msg,
    }

    [EnableMethod]
    [ChildOf(typeof(RouterComponent))]
    public partial class RouterNode: Entity, IDestroy, IAwake
    {
        public string InnerAddress;
        public IPEndPoint InnerIpEndPoint;
        public IPEndPoint OuterIpEndPoint;
        public IKcpTransport KcpTransport;

        public uint OuterConn
        {
            get
            {
                return (uint)this.Id;
            }
        }
        public uint InnerConn;
        public uint ConnectId;
        public long LastRecvOuterTime;
        public long LastRecvInnerTime;

        public int RouterSyncCount;
        public int SyncCount;

#region 限制外网消息数量，一秒最多50个包

        public long LastCheckTime;
        public int LimitCountPerSecond;

#endregion

        public RouterStatus Status;

        private void Awake()
        {
            long timeNow = TimeInfo.Instance.ServerNow();
            this.LastRecvInnerTime = timeNow;
            this.LastRecvOuterTime = timeNow;
            this.OuterIpEndPoint = null;
            this.InnerIpEndPoint = null;
            this.RouterSyncCount = 0;
            this.InnerConn = 0;
        }

        private void Destroy()
        {
            this.InnerConn = 0;
            this.LastRecvInnerTime = 0;
            this.LastRecvOuterTime = 0;
            this.OuterIpEndPoint = null;
            this.InnerIpEndPoint = null;
            this.InnerAddress = null;
            this.RouterSyncCount = 0;
            this.SyncCount = 0;
        }

        public bool CheckOuterCount(long timeNow)
        {
            if (this.LastCheckTime == 0)
            {
                this.LastCheckTime = timeNow;
            }

            if (timeNow - this.LastCheckTime > 1000)
            {
                //Log.Debug($"router recv packet per second: {self.LimitCountPerSecond}");
                this.LimitCountPerSecond = 0;
                this.LastCheckTime = timeNow;
            }

            if (++this.LimitCountPerSecond > 1000)
            {
                return false;
            }

            return true;
        }

        public class RouterNode_AwakeSystem: AwakeSystem<RouterNode>
        {
            protected override void Awake(RouterNode self)
            {
                self.Awake();
            }
        }

        public class RouterNode_DestroySystem: DestroySystem<RouterNode>
        {
            protected override void Destroy(RouterNode self)
            {
                self.Destroy();
            }
        }
    }
}