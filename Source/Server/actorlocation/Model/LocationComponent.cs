using System.Collections.Generic;
using System;

namespace ET.Server
{
    [EnableMethod]
    [ChildOf(typeof(LocationOneType))]
    public partial class LockInfo: Entity, IAwake<ActorId, CoroutineLock>, IDestroy
    {
        public ActorId LockActorId;

        public CoroutineLock CoroutineLock
        {
            get;
            set;
        }

        private void Awake(ActorId lockActorId, CoroutineLock coroutineLock)
        {
            this.CoroutineLock = coroutineLock;
            this.LockActorId = lockActorId;
        }

        private void Destroy()
        {
            this.CoroutineLock.Dispose();
            this.LockActorId = default;
        }

        public class LockInfo_ET_ActorId_ET_CoroutineLock_AwakeSystem: AwakeSystem<LockInfo, ET.ActorId, ET.CoroutineLock>
        {
            protected override void Awake(LockInfo self, ET.ActorId lockActorId, ET.CoroutineLock coroutineLock)
            {
                self.Awake(lockActorId, coroutineLock);
            }
        }

        public class LockInfo_DestroySystem: DestroySystem<LockInfo>
        {
            protected override void Destroy(LockInfo self)
            {
                self.Destroy();
            }
        }
    }

    [EnableMethod]
    [FriendOf(typeof(LockInfo))]
    [ChildOf(typeof(LocationManagerComoponent))]
    public partial class LocationOneType: Entity, IAwake
    {
        public readonly Dictionary<long, ActorId> locations = new();

        public readonly Dictionary<long, EntityRef<LockInfo>> lockInfos = new();

        private void Awake()
        {
        }

        public async ETTask Add(long key, ActorId instanceId)
        {
            long coroutineLockType = (this.Id << 32) | CoroutineLockType.Location;
            using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(coroutineLockType, key))
            {
                this.locations[key] = instanceId;
                Log.Info($"location add key: {key} instanceId: {instanceId}");
            }
        }

        public async ETTask Remove(long key)
        {
            long coroutineLockType = (this.Id << 32) | CoroutineLockType.Location;
            using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(coroutineLockType, key))
            {
                this.locations.Remove(key);
                Log.Info($"location remove key: {key}");
            }
        }

        public async ETTask Lock(long key, ActorId actorId, int time = 0)
        {
            long coroutineLockType = (this.Id << 32) | CoroutineLockType.Location;
            CoroutineLock coroutineLock = await this.Root().GetComponent<CoroutineLockComponent>().Wait(coroutineLockType, key);

            LockInfo lockInfo = this.AddChild<LockInfo, ActorId, CoroutineLock>(actorId, coroutineLock);
            this.lockInfos.Add(key, lockInfo);

            Log.Info($"location lock key: {key} instanceId: {actorId}");

            if (time > 0)
            {
                async ETTask TimeWaitAsync()
                {
                    long lockInfoInstanceId = lockInfo.InstanceId;
                    await this.Root().GetComponent<TimerComponent>().WaitAsync(time);
                    if (lockInfo.InstanceId != lockInfoInstanceId)
                    {
                        return;
                    }
                    Log.Info($"location timeout unlock key: {key} instanceId: {actorId} newInstanceId: {actorId}");
                    this.UnLock(key, actorId, actorId);
                }
                TimeWaitAsync().NoContext();
            }
        }

        public void UnLock(long key, ActorId oldActorId, ActorId newInstanceId)
        {
            if (!this.lockInfos.TryGetValue(key, out EntityRef<LockInfo> lockInfoRef))
            {
                Log.Error($"location unlock not found key: {key} {oldActorId}");
                return;
            }

            LockInfo lockInfo = lockInfoRef;
            if (oldActorId != lockInfo.LockActorId)
            {
                Log.Error($"location unlock oldInstanceId is different: {key} {oldActorId}");
                return;
            }

            Log.Info($"location unlock key: {key} instanceId: {oldActorId} newInstanceId: {newInstanceId}");

            this.locations[key] = newInstanceId;

            this.lockInfos.Remove(key);

            // 解锁
            lockInfo.Dispose();
        }

        public async ETTask<ActorId> Get(long key)
        {
            long coroutineLockType = (this.Id << 32) | CoroutineLockType.Location;
            using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(coroutineLockType, key))
            {
                this.locations.TryGetValue(key, out ActorId actorId);
                Log.Info($"location get key: {key} actorId: {actorId}");
                return actorId;
            }
        }

        public class LocationOneType_AwakeSystem: AwakeSystem<LocationOneType>
        {
            protected override void Awake(LocationOneType self)
            {
                self.Awake();
            }
        }
    }

    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class LocationManagerComoponent: Entity, IAwake
    {

        private void Awake()
        {
        }

        public LocationOneType Get(int locationType)
        {
            LocationOneType locationOneType = this.GetChild<LocationOneType>(locationType);
            if (locationOneType != null)
            {
                return locationOneType;
            }
            locationOneType = this.AddChildWithId<LocationOneType>(locationType);
            return locationOneType;
        }

        public class LocationManagerComoponent_AwakeSystem: AwakeSystem<LocationManagerComoponent>
        {
            protected override void Awake(LocationManagerComoponent self)
            {
                self.Awake();
            }
        }
    }
}