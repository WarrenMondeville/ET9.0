using System.Collections.Generic;

namespace ET.Client
{
    [ComponentOf(typeof(Scene))]
    public class ServerInfosComponent:Entity,IAwake, IDestroy
    {
        public List<ServerInfo> ServerInfoList { get; set; }
        public int CurrentServerId { get; set; }
    }
}