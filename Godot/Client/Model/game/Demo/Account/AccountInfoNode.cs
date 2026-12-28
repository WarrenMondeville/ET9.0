namespace Lemon.Client
{
    public partial class AccountInfoNode:Entity,IDestroy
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