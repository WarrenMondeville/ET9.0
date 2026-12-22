using System;

namespace ET
{
    public partial class CoroutineLock: Entity, IAwake<long, long, int>, IDestroy
    {
        public long type;
        public long key;
        public int level;

        public void Awake(long type, long k, int count)
        {
            this.type = type;
            this.key = k;
            this.level = count;
        }

        public void Destroy()
        {
            this.Scene<CoroutineLockComponent>().RunNextCoroutine(this.type, this.key, this.level + 1);
            this.type = 0;
            this.key = 0;
            this.level = 0;
        }



    }
}