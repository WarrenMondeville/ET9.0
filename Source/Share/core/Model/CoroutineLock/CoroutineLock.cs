using System;

namespace ET
{
    [EnableMethod]
    [ChildOf(typeof(CoroutineLockQueue))]
    public partial class CoroutineLock: Entity, IAwake<long, long, int>, IDestroy
    {
        public long type;
        public long key;
        public int level;

        private void Awake(long type, long k, int count)
        {
            this.type = type;
            this.key = k;
            this.level = count;
        }

        private void Destroy()
        {
            this.Scene<CoroutineLockComponent>().RunNextCoroutine(this.type, this.key, this.level + 1);
            this.type = 0;
            this.key = 0;
            this.level = 0;
        }

        public class CoroutineLock_long_long_int_AwakeSystem: AwakeSystem<CoroutineLock, long, long, int>
        {
            protected override void Awake(CoroutineLock self, long type, long k, int count)
            {
                self.Awake(type, k, count);
            }
        }

        public class CoroutineLock_DestroySystem: DestroySystem<CoroutineLock>
        {
            protected override void Destroy(CoroutineLock self)
            {
                self.Destroy();
            }
        }

    }
}