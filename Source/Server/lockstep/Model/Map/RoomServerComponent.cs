using System.Collections.Generic;

namespace ET.Server
{
    public partial class RoomServerComponent: Entity, IAwake<List<long>>
    {
        public void Awake(List<long> playerIds)
        {
            foreach (long id in playerIds)
            {
                this.AddChildWithId<RoomPlayer>(id);
            }
        }

        public bool IsAllPlayerProgress100()
        {
            foreach (RoomPlayer roomPlayer in this.Children.Values)
            {
                if (roomPlayer.Progress != 100)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
