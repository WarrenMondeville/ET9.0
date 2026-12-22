namespace ET.Client
{
    public partial class AccountInfoComponent:Entity,IDestroy
    {
        public string Token { get; set; }
        public long AccountId{ get; set; }
        public string RealmKey{ get; set; }
        public string RealmAddress{ get; set; }

        public void Destroy()
        {
            this.Token = string.Empty;
            this.AccountId = 0;
        }


    }
}