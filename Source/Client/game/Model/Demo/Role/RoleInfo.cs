namespace ET.Client
{
    [EnableMethod]
    [ChildOf(typeof(RoleInfosComponent))]
    public partial class RoleInfo:Entity,IAwake
    {
        public string Name;
        public int ServerId;
        public int State;
        public long AccountId;
        public long LastLoginTime;
        public long CreateTime;
        

        public void FromMessage(RoleInfoProto roleinfoProto)
        {
            //self.Id = roleinfoProto.Id;
            this.Name = roleinfoProto.Name;
            this.State = roleinfoProto.State;
            this.AccountId = roleinfoProto.AccountId;
            this.CreateTime = roleinfoProto.CreateTime;
            this.ServerId = roleinfoProto.ServerId;
            this.LastLoginTime = roleinfoProto.LastLoginTime;
        }

        public RoleInfoProto ToMessage()
        {
            return RoleInfoProto.Create().With(__m => { __m.Id = this.Id; __m.Name = this.Name; __m.State = this.State; __m.AccountId = this.AccountId; __m.CreateTime = this.CreateTime; __m.ServerId = this.ServerId; __m.LastLoginTime = this.LastLoginTime; });
        }
    }
}