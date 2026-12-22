using System.Collections.Generic;

namespace ET
{
    [EnableMethod]
    [ChildOf(typeof(CoroutineLockComponent))]
    public partial class CoroutineLockQueueType: Entity, IAwake
    {

        private void Awake()
        {
        }

        public CoroutineLockQueue Get(long key)
        {
            return this.GetChild<CoroutineLockQueue>(key);
        }

        public CoroutineLockQueue New(long key)
        {
            CoroutineLockQueue queue = this.AddChildWithId<CoroutineLockQueue, long>(key, this.Id, true);
            return queue;
        }

        public void Remove(long key)
        {
            this.RemoveChild(key);
        }

        public async ETTask<CoroutineLock> Wait(long key, int time)
        {
            CoroutineLockQueue queue = this.Get(key) ?? this.New(key);
            return await queue.Wait(time);
        }

        public void Notify(long key, int level)
        {
            CoroutineLockQueue queue = this.Get(key);
            if (queue == null)
            {
                return;
            }

            if (!queue.Notify(level))
            {
                this.Remove(key);
            }
        }

        public class CoroutineLockQueueType_AwakeSystem: AwakeSystem<CoroutineLockQueueType>
        {
            protected override void Awake(CoroutineLockQueueType self)
            {
                self.Awake();
            }
        }

    }
}