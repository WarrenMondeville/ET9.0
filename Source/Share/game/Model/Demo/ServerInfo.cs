

namespace ET
{

    public enum SErverStatus
    {
        Normal = 0,
        Stop =1,
        
    }
    [ChildOf]
    public class ServerInfo:Entity,IAwake
    {
        public int Status { get; set; }
        public string ServerName { get; set; }
    }
}