using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class RouterAddressComponent: Entity, IAwake<string>
    {
        public AddressFamily AddressFamily { get; set; }
        public string Address;
        public HttpGetRouterResponse Info;
        public int RouterIndex;

        private void Awake(string address)
        {
            this.Address = address;
            string ip = this.Address.Substring(0, this.Address.LastIndexOf(":"));
            this.AddressFamily = IPAddress.Parse(ip).AddressFamily;
        }

        public async ETTask Init()
        {
            await this.GetAllRouter();
        }

        private async ETTask GetAllRouter()
        {
            string url = $"http://{this.Address}/get_router?v={RandomGenerator.RandUInt32()}";
            Log.Debug($"start get router info: {url}");
            string routerInfo = await HttpClientHelper.Get(url);
            Log.Debug($"recv router info: {routerInfo}");
            HttpGetRouterResponse httpGetRouterResponse = MongoHelper.FromJson<HttpGetRouterResponse>(routerInfo);
            this.Info = httpGetRouterResponse;
            Log.Debug($"start get router info finish: {MongoHelper.ToJson(httpGetRouterResponse)}");

            // 打乱顺序
            RandomGenerator.BreakRank(this.Info.Routers);

            this.WaitTenMinGetAllRouter().NoContext();
        }

        // 等10分钟再获取一次
        public async ETTask WaitTenMinGetAllRouter()
        {
            await this.Root().GetComponent<TimerComponent>().WaitAsync(5 * 60 * 1000);
            if (this.IsDisposed)
            {
                return;
            }
            await this.GetAllRouter();
        }

        public IPEndPoint GetAddress()
        {
            if (this.Info.Routers.Count == 0)
            {
                return null;
            }

            string address = this.Info.Routers[this.RouterIndex++ % this.Info.Routers.Count];
            Log.Info($"get router address: {this.RouterIndex - 1} {address}");
            string[] ss = address.Split(':');
            IPAddress ipAddress = IPAddress.Parse(ss[0]);
            if (this.AddressFamily == AddressFamily.InterNetworkV6)
            {
                ipAddress = ipAddress.MapToIPv6();
            }
            return new IPEndPoint(ipAddress, int.Parse(ss[1]));
        }

        public IPEndPoint GetRealmAddress(string account)
        {
            int v = account.Mode(this.Info.Realms.Count);
            string address = this.Info.Realms[v];

            IPAddress ipAddress = IPAddress.Parse(address.Substring(0, address.LastIndexOf(":")));
            int port = int.Parse(address.Substring(address.LastIndexOf(":") + 1));
            //if (self.IPAddress.AddressFamily == AddressFamily.InterNetworkV6)
            //{
            //    ipAddress = ipAddress.MapToIPv6();
            //}
            return new IPEndPoint(ipAddress, port);
        }

        public class RouterAddressComponent_string_AwakeSystem: AwakeSystem<RouterAddressComponent, string>
        {
            protected override void Awake(RouterAddressComponent self, string address)
            {
                self.Awake(address);
            }
        }

    }
}