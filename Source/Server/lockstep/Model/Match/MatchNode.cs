using System.Collections.Generic;

namespace Lemon.Server
{
    public partial class MatchNode: Entity
    {
        public List<long> waitMatchPlayers = new();
    }
}
