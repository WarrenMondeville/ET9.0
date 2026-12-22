using System.Collections.Generic;

namespace ET.Client
{
    public partial class ServerInfosComponent:Entity,IAwake, IDestroy
    {
        public List<ServerInfo> ServerInfoList { get; set; }
        public int CurrentServerId { get; set; }

        public void Destroy()
        {
            foreach (ServerInfo serverInfo in this.ServerInfoList)
            {
                serverInfo?.Dispose();
            }
            this.ServerInfoList.Clear();
        }

        public void Awake()
        {
            this.ServerInfoList = new List<ServerInfo>();
        }



    }
}