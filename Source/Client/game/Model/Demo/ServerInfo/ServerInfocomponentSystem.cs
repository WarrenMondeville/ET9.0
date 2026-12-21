using System.Collections.Generic;

namespace ET.Client
{
    [FriendOf(typeof(ServerInfosComponent))]
    public class ServerInfoComponentDestroySystem: DestroySystem<ServerInfosComponent>
    {
        protected override void Destroy(ServerInfosComponent self)
        {
            foreach (ServerInfo serverInfo in self.ServerInfoList)
            {
                serverInfo?.Dispose();
            }
            self.ServerInfoList.Clear();
        }
    }

    [FriendOf(typeof(ServerInfosComponent))]
    public class ServerInfosComponentAwakeSystem: AwakeSystem<ServerInfosComponent>
    {
        protected override void Awake(ServerInfosComponent self)
        {
            self.ServerInfoList = new List<ServerInfo>();
        }
    }

    public static class ServerInfocomponentSystem
    {

    }
}