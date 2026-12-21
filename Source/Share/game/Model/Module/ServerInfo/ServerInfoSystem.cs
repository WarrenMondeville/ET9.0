namespace ET
{
    [FriendOf(typeof(ET.ServerInfo))]
    public static class ServerInfoSystem
    {
        public static void FromMessage(this ServerInfo self, ServerInfoProto serverInfoProto)
        {
            //self.Id = serverInfoProto.Id;
            self.Status = serverInfoProto.Status;
            self.ServerName = serverInfoProto.ServerName;
        }

        public static ServerInfoProto ToMessage(this ServerInfo self)
        {
            return ServerInfoProto.Create().With(__m => { __m.Id = (int)self.Id; __m.Status = self.Status; __m.ServerName = self.ServerName; });
        }
    }
}