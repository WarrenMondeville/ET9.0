using System.Net;
using System;
namespace ET.Client
{
    [EnableMethod]
    [ChildOf(typeof(NetComponent))]
    public partial class RouterConnector: Entity, IAwake, IDestroy
    {
        public byte Flag { get; set; }

        private void Awake()
        {
            NetComponent netComponent = this.GetParent<NetComponent>();
            KService kService = (KService)netComponent.AService;
            kService.AddRouterAckCallback(this.Id, (flag) =>
            {
                this.Flag = flag;
            });
        }

        private void Destroy()
        {
            NetComponent netComponent = this.GetParent<NetComponent>();
            KService kService = (KService)netComponent.AService;
            kService.RemoveRouterAckCallback(this.Id);
        }

        public void Connect(byte[] bytes, int index, int length, IPEndPoint ipEndPoint)
        {
            NetComponent netComponent = this.GetParent<NetComponent>();
            KService kService = (KService)netComponent.AService;
            kService.Transport.Send(bytes, index, length, ipEndPoint, ChannelType.Connect);
        }

        public class RouterConnector_AwakeSystem: AwakeSystem<RouterConnector>
        {
            protected override void Awake(RouterConnector self)
            {
                self.Awake();
            }
        }

        public class RouterConnector_DestroySystem: DestroySystem<RouterConnector>
        {
            protected override void Destroy(RouterConnector self)
            {
                self.Destroy();
            }
        }

    }
}