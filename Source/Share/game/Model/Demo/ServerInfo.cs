

namespace ET
{

    public enum SErverStatus
    {
        Normal = 0,
        Stop =1,
        
    }
    [EnableMethod]
    [ChildOf]
    public partial class ServerInfo:Entity,IAwake
    {
        public int Status { get; set; }
        public string ServerName { get; set; }

        public void FromMessage(ServerInfoProto serverInfoProto)
        {
            //self.Id = serverInfoProto.Id;
            this.Status = serverInfoProto.Status;
            this.ServerName = serverInfoProto.ServerName;
        }

        public ServerInfoProto ToMessage()
        {
            return ServerInfoProto.Create().With(__m => { __m.Id = (int)this.Id; __m.Status = this.Status; __m.ServerName = this.ServerName; });
        }
    }
}