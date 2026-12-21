using System.Linq;

namespace ET.Server
{
    [FriendOf(typeof(PlayerComponent))]
    public static partial class PlayerComponentSystem
    {
        public static void Add(this PlayerComponent self, Player player)
        {
            self.idPlayers[player.Account] = player;
        }

        public static Player Get(this PlayerComponent self, long id)
        {
            self.idPlayers.TryGetValue(id, out EntityRef<Player> player);
            return player;
        }

        public static Player GetByAccount(this PlayerComponent self, string account)
        {
            if (!long.TryParse(account, out long accountId))
            {
                return null;
            }
            return self.Get(accountId);
        }

        public static void Remove(this PlayerComponent self, long id)
        {
            if (self.idPlayers.Remove(id, out EntityRef<Player> playerRef))
            {
                Player player = playerRef.Entity;
                player?.Dispose();
            }
        }

        public static void Remove(this PlayerComponent self, Player player)
        {
            self.idPlayers.Remove(player.Account);
            player.Dispose();
        }

        public static Player[] GetAll(this PlayerComponent self)
        {
            return self.idPlayers.Values.Where(p => p != null).Select(p => (Player)p).ToArray();
        }
    }
}
