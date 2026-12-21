namespace ET.Server
{
    [FriendOf(typeof(ET.Server.RoleInfo))]
    public static class RoleInfoSystem
    {
        public static void FromMessage(this RoleInfo self, RoleInfoProto roleinfoProto)
        {
            //self.Id = roleinfoProto.Id;
            self.Name = roleinfoProto.Name;
            self.State = roleinfoProto.State;
            self.AccountId = roleinfoProto.AccountId;
            self.CreateTime = roleinfoProto.CreateTime;
            self.ServerId = roleinfoProto.ServerId;
            self.LastLoginTime = roleinfoProto.LastLoginTime;
        }

        public static RoleInfoProto ToMessage(this RoleInfo self)
        {
            return RoleInfoProto.Create().With(__m => { __m.Id = self.Id; __m.Name = self.Name; __m.State = self.State; __m.AccountId = self.AccountId; __m.CreateTime = self.CreateTime; __m.ServerId = self.ServerId; __m.LastLoginTime = self.LastLoginTime; });
        }
    }
}