namespace ET.Server
{
    [EntitySystemOf(typeof(Player))]
    public static partial class PlayerSystem
    {
        [EntitySystem]
        private static void Awake(this Player self, string account)
        {
            self.Account = long.TryParse(account, out long accountId) ? accountId : account.GetHashCode();
        }

        [EntitySystem]
        private static void Awake(this Player self, long account, long roleId)
        {
            self.Account = account;
            self.UnitId = roleId;
        }

        [EntitySystem]
        private static void Destroy(this Player self)
        {
            self.Account = 0;
            self.UnitId = 0;
            self.ChatInfoInstanceId = 0;
            self.SessionInstanceId = 0;
            self.PlayerState = PlayerState.Disconnect;
        }
    }
}
