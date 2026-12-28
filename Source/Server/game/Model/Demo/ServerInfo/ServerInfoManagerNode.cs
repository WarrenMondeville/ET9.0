using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    public partial class ServerInfoManagerNode:Entity,IAwake,IDestroy
    {
        public List<ServerInfo> ServerInfos { get; set; } = new List<ServerInfo>();

        public void Awake()
        {
            this.AwakeAsync().Forget();
        }

        public void Destroy()
        {
            foreach (ServerInfo serverInfo in this.ServerInfos)
            {
                serverInfo?.Dispose();
            }
            this.ServerInfos.Clear();
        }

        public async UniTask AwakeAsync()
        {
            var serverInfoList = await this.Root().GetNode<DBManagerNode>().GetZoneDB(this.Zone()).Query<ServerInfo>(d => true);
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
                    await this.Root().GetNode<DBManagerNode>().GetZoneDB(this.Zone()).Save(newServerInfo);
                }
                return;
            }

            this.ServerInfos = serverInfoList;
        }

        public List<ServerInfo> GetServerInfos()
        {
            return this.ServerInfos;
        }


    }
}
