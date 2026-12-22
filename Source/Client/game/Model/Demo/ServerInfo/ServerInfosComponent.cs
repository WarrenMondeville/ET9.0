using System.Collections.Generic;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class ServerInfosComponent:Entity,IAwake, IDestroy
    {
        public List<ServerInfo> ServerInfoList { get; set; }
        public int CurrentServerId { get; set; }

        private void Destroy()
        {
            foreach (ServerInfo serverInfo in this.ServerInfoList)
            {
                serverInfo?.Dispose();
            }
            this.ServerInfoList.Clear();
        }

        private void Awake()
        {
            this.ServerInfoList = new List<ServerInfo>();
        }

        public class ServerInfosComponent_DestroySystem: DestroySystem<ServerInfosComponent>
        {
            protected override void Destroy(ServerInfosComponent self)
            {
                self.Destroy();
            }
        }

        public class ServerInfosComponent_AwakeSystem: AwakeSystem<ServerInfosComponent>
        {
            protected override void Awake(ServerInfosComponent self)
            {
                self.Awake();
            }
        }

    }
}