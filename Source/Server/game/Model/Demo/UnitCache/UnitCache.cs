using System.Collections.Generic;

namespace Lemon.Server
{
    public interface IUnitCache
    {
    }

    public class UnitCache: Entity
    {
        public string key { get; set; }
        public Dictionary<string, byte[]> TypeBytes = new Dictionary<string, byte[]>();
    }
}
