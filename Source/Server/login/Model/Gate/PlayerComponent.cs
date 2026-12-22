using System.Collections.Generic;
using System.Linq;

namespace ET.Server
{
	[EnableMethod]
	[ComponentOf(typeof(Scene))]
	public partial class PlayerComponent : Entity, IAwake, IDestroy
	{
		public readonly Dictionary<long, EntityRef<Player>> idPlayers = new Dictionary<long, EntityRef<Player>>();

		public void Add(Player player)
		{
		    this.idPlayers[player.Account] = player;
		}

		public Player Get(long id)
		{
		    this.idPlayers.TryGetValue(id, out EntityRef<Player> player);
		    return player;
		}

		public Player GetByAccount(string account)
		{
		    if (!long.TryParse(account, out long accountId))
		    {
		        return null;
		    }
		    return this.Get(accountId);
		}

		public void Remove(long id)
		{
		    if (this.idPlayers.Remove(id, out EntityRef<Player> playerRef))
		    {
		        Player player = playerRef.Entity;
		        player?.Dispose();
		    }
		}

		public void Remove(Player player)
		{
		    this.idPlayers.Remove(player.Account);
		    player.Dispose();
		}

		public Player[] GetAll()
		{
		    return this.idPlayers.Values.Where(p => p != null).Select(p => (Player)p).ToArray();
		}
	}
}
