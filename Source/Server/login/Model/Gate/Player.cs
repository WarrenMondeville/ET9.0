namespace ET.Server
{
    public enum PlayerState
    {
        Disconnect,
        Gate,
        Game,
    }

    [EnableMethod]
    [ChildOf(typeof(PlayerComponent))]
    public sealed partial class Player : Entity, IAwake<string>, IAwake<long, long>, IDestroy
    {
        public long Account { get; set; }

        public long UnitId { get; set; }

        public PlayerState PlayerState { get; set; }

        public long ChatInfoInstanceId { get; set; }

        public long SessionInstanceId { get; set; }

        private void Awake(string account)
        {
            this.Account = long.TryParse(account, out long accountId) ? accountId : account.GetHashCode();
        }

        private void Awake(long account, long roleId)
        {
            this.Account = account;
            this.UnitId = roleId;
        }

        private void Destroy()
        {
            this.Account = 0;
            this.UnitId = 0;
            this.ChatInfoInstanceId = 0;
            this.SessionInstanceId = 0;
            this.PlayerState = PlayerState.Disconnect;
        }

        public class Player_string_AwakeSystem: AwakeSystem<Player, string>
        {
            protected override void Awake(Player self, string account)
            {
                self.Awake(account);
            }
        }

        public class Player_long_long_AwakeSystem: AwakeSystem<Player, long, long>
        {
            protected override void Awake(Player self, long account, long roleId)
            {
                self.Awake(account, roleId);
            }
        }

        public class Player_DestroySystem: DestroySystem<Player>
        {
            protected override void Destroy(Player self)
            {
                self.Destroy();
            }
        }
    }
}
