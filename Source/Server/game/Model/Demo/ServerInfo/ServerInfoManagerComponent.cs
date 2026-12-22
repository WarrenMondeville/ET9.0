using System.Collections.Generic;

namespace ET.Server
{
    [EnableMethod]
    [FriendOf(typeof(ServerInfo))]
    [ComponentOf(typeof(Scene))]
    public partial class ServerInfoManagerComponent:Entity,IAwake,IDestroy
    {
        public List<ServerInfo> ServerInfos { get; set; } = new List<ServerInfo>();

        private void Awake()
        {
            this.AwakeAsync().NoContext();
        }

        private void Destroy()
        {
            foreach (ServerInfo serverInfo in this.ServerInfos)
            {
                serverInfo?.Dispose();
            }
            this.ServerInfos.Clear();
        }

        public async ETTask AwakeAsync()
        {
            var serverInfoList = await this.Root().GetComponent<DBManagerComponent>().GetZoneDB(this.Zone()).Query<ServerInfo>(d => true);
            if (serverInfoList == null || serverInfoList.Count <= 0)
            {
                Log.Error("ServerInfo count is zero");
                this.ServerInfos = new List<ServerInfo>();
                var serverInfoConfigs = ServerInfoConfigCategory.Instance.GetAll();
                foreach (var info in serverInfoConfigs.Values)
                {
                    ServerInfo newServerInfo = this.AddChildWithId<ServerInfo>(info.Id);
                    newServerInfo.ServerName = info.ServerName;
                    newServerInfo.Status = (int)SErverStatus.Normal;
                    this.ServerInfos.Add(newServerInfo);
                    await this.Root().GetComponent<DBManagerComponent>().GetZoneDB(this.Zone()).Save(newServerInfo);
                }
                return;
            }

            this.ServerInfos = serverInfoList;
        }

        public List<ServerInfo> GetServerInfos()
        {
            return this.ServerInfos;
        }

        public class ServerInfoManagerComponent_AwakeSystem: AwakeSystem<ServerInfoManagerComponent>
        {
            protected override void Awake(ServerInfoManagerComponent self)
            {
                self.Awake();
            }
        }

        public class ServerInfoManagerComponent_DestroySystem: DestroySystem<ServerInfoManagerComponent>
        {
            protected override void Destroy(ServerInfoManagerComponent self)
            {
                self.Destroy();
            }
        }
    }
}
