using System.Collections.Generic;

namespace ET.Server
{
    public static class MatchComponentSystem
    {
        /// <summary>
        /// 攒够 LSConstValue.MatchCount 个玩家后，向 Map 申请房间，并把房间 ActorId 通知每个玩家。
        /// </summary>
        public static async ETTask Match(this MatchComponent self, long playerId)
        {
            if (self.waitMatchPlayers.Contains(playerId))
            {
                return;
            }

            self.waitMatchPlayers.Add(playerId);

            if (self.waitMatchPlayers.Count < LSConstValue.MatchCount)
            {
                return;
            }

            // 申请一个房间
            Fiber fiber = self.Fiber();
            List<StartSceneConfig> maps = StartSceneConfigCategory.Instance.GetBySceneType(self.Zone(), SceneType.LSMap);
            StartSceneConfig startSceneConfig = RandomGenerator.RandomArray(maps);
            Match2Map_GetRoom match2MapGetRoom = Match2Map_GetRoom.Create();
            List<long> playerIds = new List<long>(self.waitMatchPlayers);
            foreach (long id in playerIds)
            {
                match2MapGetRoom.PlayerIds.Add(id);
            }

            self.waitMatchPlayers.Clear();

            Scene root = self.Root();
            EntityRef<Scene> rootRef = root;
            Map2Match_GetRoom map2MatchGetRoom = await root.GetComponent<MessageSender>().Call(
                startSceneConfig.ActorId, match2MapGetRoom) as Map2Match_GetRoom;

            Match2G_NotifyMatchSuccess match2GNotifyMatchSuccess = Match2G_NotifyMatchSuccess.Create();
            match2GNotifyMatchSuccess.ActorId = map2MatchGetRoom.ActorId;
            root = rootRef;
            MessageLocationSenderComponent messageLocationSenderComponent = root.GetComponent<MessageLocationSenderComponent>();

            foreach (long id in playerIds) // 这里发消息线程不会修改PlayerInfo，所以可以直接使用
            {
                messageLocationSenderComponent.Get(LocationType.Player).Send(id, match2GNotifyMatchSuccess);
                // 等待进入房间的确认消息，如果超时要通知所有玩家退出房间，重新匹配
            }
        }
    }
}
