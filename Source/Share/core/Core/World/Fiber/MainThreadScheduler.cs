using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace Lemon
{
    internal class MainThreadScheduler: IScheduler
    {
        private readonly ConcurrentQueue<int> idQueue = new();
        private readonly ConcurrentQueue<int> addIds = new();
        private readonly FiberManager fiberManager;
        private readonly ThreadSynchronizationContext threadSynchronizationContext = new();
        private readonly SynchronizationContext originalSynchronizationContext;
        private readonly int mainThreadId;
        private Fiber firstFiber;

        public MainThreadScheduler(FiberManager fiberManager)
        {
            // 保存主线程原本的上下文（Unity Editor 下为 UnitySynchronizationContext），Fiber 调度结束后必须还原
            this.originalSynchronizationContext = SynchronizationContext.Current;
            this.mainThreadId = Environment.CurrentManagedThreadId;
            SynchronizationContext.SetSynchronizationContext(this.threadSynchronizationContext);
            this.fiberManager = fiberManager;
        }

        public void Dispose()
        {
            this.addIds.Clear();
            this.idQueue.Clear();
            if (Environment.CurrentManagedThreadId == this.mainThreadId)
            {
                SynchronizationContext.SetSynchronizationContext(this.originalSynchronizationContext);
            }
        }

        public void Update()
        {
            SynchronizationContext.SetSynchronizationContext(this.threadSynchronizationContext);
            this.threadSynchronizationContext.Update();
            
            int count = this.idQueue.Count;
            while (count-- > 0)
            {
                if (!this.idQueue.TryDequeue(out int id))
                {
                    continue;
                }

                Fiber fiber = this.fiberManager.Get(id);
                if (fiber == null)
                {
                    continue;
                }
                
                if (fiber.IsDisposed)
                {
                    continue;
                }
                
                Fiber.Instance = fiber;
                SynchronizationContext.SetSynchronizationContext(fiber.ThreadSynchronizationContext);
                fiber.Update();
                this.idQueue.Enqueue(id);
            }
            
            Fiber.Instance = this.firstFiber;
            // Fiber调度完成，要还原成默认的上下文，否则unity的回调会找不到正确的上下文
            SynchronizationContext.SetSynchronizationContext(this.originalSynchronizationContext);
        }

        public void LateUpdate()
        {
            int count = this.idQueue.Count;
            while (count-- > 0)
            {
                if (!this.idQueue.TryDequeue(out int id))
                {
                    continue;
                }

                Fiber fiber = this.fiberManager.Get(id);
                if (fiber == null)
                {
                    continue;
                }

                if (fiber.IsDisposed)
                {
                    continue;
                }

                Fiber.Instance = fiber;
                SynchronizationContext.SetSynchronizationContext(fiber.ThreadSynchronizationContext);
                fiber.LateUpdate();
                this.idQueue.Enqueue(id);
            }

            while (this.addIds.Count > 0)
            {
                this.addIds.TryDequeue(out int result);
                this.idQueue.Enqueue(result);
            }
            
            Fiber.Instance = this.firstFiber;
            // Fiber调度完成，要还原成默认的上下文，否则unity的回调会找不到正确的上下文
            SynchronizationContext.SetSynchronizationContext(this.originalSynchronizationContext);
        }


        public void Add(int fiberId = 0)
        {
            this.addIds.Enqueue(fiberId);
            this.firstFiber ??= this.fiberManager.Get(fiberId);
        }
    }
}
