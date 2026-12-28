using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon
{
    public partial class CoroutineLockQueueType: Entity, IAwake
    {

        public void Awake()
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

        public async UniTask<CoroutineLock> Wait(long key, int time)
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


    }
}