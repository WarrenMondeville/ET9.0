using System.Collections.Generic;

namespace ET.Server
{
    public class ChatInfoUnitsComponent: Entity
    {
        public Dictionary<long, EntityRef<ChatInfoUnit>> ChatInfoUnits = new Dictionary<long, EntityRef<ChatInfoUnit>>();
    }
}
