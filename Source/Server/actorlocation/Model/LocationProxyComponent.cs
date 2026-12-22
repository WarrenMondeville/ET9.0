using System;
using System.Collections.Generic;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class LocationProxyComponent: Entity, IAwake
    {

        private ActorId GetLocationSceneId(long key)
        {
            List<StartSceneConfig> locationConfigs = StartSceneConfigCategory.Instance.GetBySceneType(this.Zone(), SceneType.Location);
            return locationConfigs[(int)(key % locationConfigs.Count)].ActorId;
        }

        public async ETTask Add(int type, long key, ActorId actorId)
        {
            Fiber fiber = this.Fiber();
            Log.Info($"location proxy add {key}, {actorId} {TimeInfo.Instance.ServerNow()}");
            ObjectAddRequest objectAddRequest = ObjectAddRequest.Create();
            objectAddRequest.Type = type;
            objectAddRequest.Key = key;
            objectAddRequest.ActorId = actorId;
            await fiber.Root.GetComponent<MessageSender>().Call(this.GetLocationSceneId(key), objectAddRequest);
        }

        public async ETTask Lock(int type, long key, ActorId actorId, int time = 60000)
        {
            Fiber fiber = this.Fiber();
            Log.Info($"location proxy lock {key}, {actorId} {TimeInfo.Instance.ServerNow()}");

            ObjectLockRequest objectLockRequest = ObjectLockRequest.Create();
            objectLockRequest.Type = type;
            objectLockRequest.Key = key;
            objectLockRequest.ActorId = actorId;
            objectLockRequest.Time = time;
            await fiber.Root.GetComponent<MessageSender>().Call(this.GetLocationSceneId(key), objectLockRequest);
        }

        public async ETTask UnLock(int type, long key, ActorId oldActorId, ActorId newActorId)
        {
            Fiber fiber = this.Fiber();
            Log.Info($"location proxy unlock {key}, {newActorId} {TimeInfo.Instance.ServerNow()}");
            ObjectUnLockRequest objectUnLockRequest = ObjectUnLockRequest.Create();
            objectUnLockRequest.Type = type;
            objectUnLockRequest.Key = key;
            objectUnLockRequest.OldActorId = oldActorId;
            objectUnLockRequest.NewActorId = newActorId;
            await fiber.Root.GetComponent<MessageSender>().Call(this.GetLocationSceneId(key), objectUnLockRequest);
        }

        public async ETTask Remove(int type, long key)
        {
            Fiber fiber = this.Fiber();
            Log.Info($"location proxy remove {key}, {TimeInfo.Instance.ServerNow()}");

            ObjectRemoveRequest objectRemoveRequest = ObjectRemoveRequest.Create();
            objectRemoveRequest.Type = type;
            objectRemoveRequest.Key = key;
            await fiber.Root.GetComponent<MessageSender>().Call(this.GetLocationSceneId(key), objectRemoveRequest);
        }

        public async ETTask<ActorId> Get(int type, long key)
        {
            if (key == 0)
            {
                throw new Exception($"get location key 0");
            }

            // location server配置到共享区，一个大战区可以配置N多个location server,这里暂时为1
            ObjectGetRequest objectGetRequest = ObjectGetRequest.Create();
            objectGetRequest.Type = type;
            objectGetRequest.Key = key;
            ObjectGetResponse response =
                    (ObjectGetResponse) await this.Root().GetComponent<MessageSender>().Call(this.GetLocationSceneId(key), objectGetRequest);
            return response.ActorId;
        }

        public async ETTask AddLocation(Entity entity, int type)
        {
            await this.Add(type, entity.Id, entity.GetActorId());
        }

        public async ETTask RemoveLocation(Entity entity, int type)
        {
            await this.Remove(type, entity.Id);
        }
    }
}