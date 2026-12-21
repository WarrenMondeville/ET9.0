namespace ET.Server
{
    [EntitySystemOf(typeof(SessionPlayerComponent))]
    public static partial class SessionPlayerComponentSystem
    {
        [EntitySystem]
        private static void Awake(this SessionPlayerComponent self)
        {
            self.IsLoginAgain = false;
        }

        [EntitySystem]
        private static void Destroy(this SessionPlayerComponent self)
        {
            if (!self.IsLoginAgain && self.Player != null)
            {
                DisconnectHelper.KickPlayer(self.Player).NoContext();
            }

            self.AccountId = 0;
            self.PlayerId = 0;
            self.IsLoginAgain = false;
        }

        public static Player GetMyPlayer(this SessionPlayerComponent self)
        {
            return self.Root().GetComponent<PlayerComponent>().Get(self.AccountId);
        }
    }
}
