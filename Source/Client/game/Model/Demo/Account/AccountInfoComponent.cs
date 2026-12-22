namespace ET.Client
{
    public partial class AccountInfoComponent:Entity,IAwake,IDestroy
    {
        public string Token { get; set; }
        public long AccountId{ get; set; }
        public string RealmKey{ get; set; }
        public string RealmAddress{ get; set; }

        private void Destroy()
        {
            this.Token = string.Empty;
            this.AccountId = 0;
        }

        public class AccountInfoComponent_DestroySystem: DestroySystem<AccountInfoComponent>
        {
            protected override void Destroy(AccountInfoComponent self)
            {
                self.Destroy();
            }
        }

    }
}