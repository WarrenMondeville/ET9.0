using System.Net;
using System;
namespace ET.Client
{
    public partial class RouterConnector: Entity, IAwake, IDestroy
    {
        public byte Flag { get; set; }

        public void Awake()
        {
            NetComponent netComponent = this.GetParent<NetComponent>();
            KService kService = (KService)netComponent.AService;
            kService.AddRouterAckCallback(this.Id, (flag) =>
            {
                this.Flag = flag;
            });
        }

        public void Destroy()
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



    }
}