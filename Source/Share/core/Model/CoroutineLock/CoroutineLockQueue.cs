using System;
using System.Collections.Generic;

namespace ET
{
    [EnableMethod]
    [ChildOf(typeof(CoroutineLockQueueType))]
    public partial class CoroutineLockQueue: Entity, IAwake<long>, IDestroy
    {
        public long type;

        public bool isStart;
        
        public Queue<WaitCoroutineLock> queue = new();

        public int Count
        {
            get
            {
                return this.queue.Count;
            }
        }

        private void Awake(long type)
        {
            this.isStart = false;
            this.type = type;
        }

        private void Destroy()
        {
            this.queue.Clear();
            this.type = 0;
            this.isStart = false;
        }

        public async ETTask<CoroutineLock> Wait(int time)
        {
            CoroutineLock coroutineLock = null;
            if (!this.isStart)
            {
                this.isStart = true;
                coroutineLock = this.AddChild<CoroutineLock, long, long, int>(this.type, this.Id, 1, true);
                return coroutineLock;
            }

            WaitCoroutineLock waitCoroutineLock = WaitCoroutineLock.Create();
            this.queue.Enqueue(waitCoroutineLock);
            if (time > 0)
            {
                long tillTime = TimeInfo.Instance.ClientFrameTime() + time;
                this.Root().GetComponent<TimerComponent>().NewOnceTimer(tillTime, TimerCoreInvokeType.CoroutineTimeout, waitCoroutineLock);
            }
            coroutineLock = await waitCoroutineLock.Wait();
            return coroutineLock;
        }

        // 返回值，是否找到了一个有效的协程锁
        public bool Notify(int level)
        {
            // 有可能WaitCoroutineLock已经超时抛出异常，所以要找到一个未处理的WaitCoroutineLock
            while (this.queue.Count > 0)
            {
                WaitCoroutineLock waitCoroutineLock = this.queue.Dequeue();

                if (waitCoroutineLock.IsDisposed())
                {
                    continue;
                }

                CoroutineLock coroutineLock = this.AddChild<CoroutineLock, long, long, int>(this.type, this.Id, level, true);

                waitCoroutineLock.SetResult(coroutineLock);
                return true;
            }
            return false;
        }

        public class CoroutineLockQueue_long_AwakeSystem: AwakeSystem<CoroutineLockQueue, long>
        {
            protected override void Awake(CoroutineLockQueue self, long type)
            {
                self.Awake(type);
            }
        }

        public class CoroutineLockQueue_DestroySystem: DestroySystem<CoroutineLockQueue>
        {
            protected override void Destroy(CoroutineLockQueue self)
            {
                self.Destroy();
            }
        }

    }
}