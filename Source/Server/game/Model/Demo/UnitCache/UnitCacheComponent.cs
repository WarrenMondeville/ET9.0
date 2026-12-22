using System.Collections.Generic;

namespace ET.Server
{
    public class UnitCacheComponent: Entity, IAwake, IDestroy
    {
        public Dictionary<string, UnitCache> UnitCaches { get; set; } = new Dictionary<string, UnitCache>();

        public List<string> UnitCacheKeyList { get; set; }
    }
}
