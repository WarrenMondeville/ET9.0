using System.Collections.Generic;

namespace Lemon.Server
{
    public class UnitCacheNode: Entity
    {
        public Dictionary<string, UnitCache> UnitCaches { get; set; } = new Dictionary<string, UnitCache>();

        public List<string> UnitCacheKeyList { get; set; }
    }
}
