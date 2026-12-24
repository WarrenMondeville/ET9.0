using System.Collections.Generic;

namespace ET.Server
{
    public partial class MatchComponent: Entity
    {
        public List<long> waitMatchPlayers = new();
    }
}
