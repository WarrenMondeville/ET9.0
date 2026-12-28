using System.Net;
using System;
namespace Lemon.Client
{
    public partial class RouterConnector: Entity, IAwake, IDestroy
    {
        public byte Flag { get; set; }

        public void Awake()
        {
            NetNode netNode = this.GetParent<NetNode>();
            KService kService = (KService)netNode.AService;
            kService.AddRouterAckCallback(this.Id, (flag) =>
            {
                this.Flag = flag;
            });
        }

        public void Destroy()
        {
            NetNode netNode = this.GetParent<NetNode>();
            KService kService = (KService)netNode.AService;
            kService.RemoveRouterAckCallback(this.Id);
        }

        public void Connect(byte[] bytes, int index, int length, IPEndPoint ipEndPoint)
        {
            NetNode netNode = this.GetParent<NetNode>();
            KService kService = (KService)netNode.AService;
            kService.Transport.Send(bytes, index, length, ipEndPoint, ChannelType.Connect);
        }



    }
}