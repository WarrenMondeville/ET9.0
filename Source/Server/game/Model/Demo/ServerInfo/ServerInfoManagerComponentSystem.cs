using System.Collections.Generic;

namespace ET.Server
{
    [FriendOf(typeof(ServerInfoManagerComponent))]
    public class ServerInfoManagerComponentAwakeSystem: AwakeSystem<ServerInfoManagerComponent>
    {
        protected override void Awake(ServerInfoManagerComponent self)
        {
            self.Awake().NoContext();
        }
    }

    [FriendOf(typeof(ServerInfoManagerComponent))]
    public class ServerInfoManagerComponentDestroySystem: DestroySystem<ServerInfoManagerComponent>
    {
        protected override void Destroy(ServerInfoManagerComponent self)
        {
            foreach (ServerInfo serverInfo in self.ServerInfos)
            {
                serverInfo?.Dispose();
            }
            self.ServerInfos.Clear();
        }
    }

    [FriendOf(typeof(ServerInfoManagerComponent))]
    [FriendOf(typeof(ServerInfo))]
    public static class ServerInfoManagerComponentSystem
    {

        public static async ETTask Awake(this ServerInfoManagerComponent self)
        {
            var serverInfoList = await self.Root().GetComponent<DBManagerComponent>().GetZoneDB(self.Zone()).Query<ServerInfo>(d => true);
            if (serverInfoList == null || serverInfoList.Count <= 0)
            {
                Log.Error("ServerInfo count is zero");
                self.ServerInfos = new List<ServerInfo>();
                var serverInfoConfigs = ServerInfoConfigCategory.Instance.GetAll();
                foreach (var info in serverInfoConfigs.Values)
                {
                    ServerInfo newServerInfo = self.AddChildWithId<ServerInfo>(info.Id);
                    newServerInfo.ServerName = info.ServerName;
                    newServerInfo.Status = (int)SErverStatus.Normal;
                    self.ServerInfos.Add(newServerInfo);
                    await self.Root().GetComponent<DBManagerComponent>().GetZoneDB(self.Zone()).Save(newServerInfo);
                }
                return;
            }

            self.ServerInfos = serverInfoList;
        }

        public static List<ServerInfo> GetServerInfos(this ServerInfoManagerComponent self)
        {
            return self.ServerInfos;
        }
    }
}
