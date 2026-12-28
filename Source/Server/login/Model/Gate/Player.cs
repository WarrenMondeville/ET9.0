namespace Lemon.Server
{
    public enum PlayerState
    {
        Disconnect,
        Gate,
        Game,
    }

    public sealed partial class Player : Entity, IAwake<string>, IAwake<long, long>, IDestroy
    {
        public long Account { get; set; }

        public long UnitId { get; set; }

        public PlayerState PlayerState { get; set; }

        public long ChatInfoInstanceId { get; set; }

        public long SessionInstanceId { get; set; }

        public void Awake(string account)
        {
            this.Account = long.TryParse(account, out long accountId) ? accountId : account.GetHashCode();
        }

        public void Awake(long account, long roleId)
        {
            this.Account = account;
            this.UnitId = roleId;
        }

        public void Destroy()
        {
            this.Account = 0;
            this.UnitId = 0;
            this.ChatInfoInstanceId = 0;
            this.SessionInstanceId = 0;
            this.PlayerState = PlayerState.Disconnect;
        }



    }
}
