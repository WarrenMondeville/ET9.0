using System.Collections.Generic;

namespace Lemon.Server
{
    public class ChatInfoUnitsNode: Entity
    {
        public Dictionary<long, EntityRef<ChatInfoUnit>> ChatInfoUnits = new Dictionary<long, EntityRef<ChatInfoUnit>>();
    }
}
