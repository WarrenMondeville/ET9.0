using System;
using System.Collections.Generic;
using System.Collections;

namespace ET
{
    public enum TimerClass
    {
        None,
        OnceTimer,
        OnceWaitTimer,
        RepeatedTimer,
    }

    public struct TimerAction
    {
        public TimerAction(TimerClass timerClass, long startTime, long time, int type, object obj)
        {
            this.TimerClass = timerClass;
            this.StartTime = startTime;
            this.Object = obj;
            this.Time = time;
            this.Type = type;
        }
        
        public TimerClass TimerClass;
        
        public int Type;

        public object Object;

        public long StartTime;

        public long Time;
    }

    public struct TimerCallback
    {
        public object Args;
    }

    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class TimerComponent: Entity, IAwake, IUpdate
    {
        /// <summary>
        /// key: time, value: timer id
        /// </summary>
        public readonly MultiMap<long, long> timeId = new();

        public readonly Queue<long> timeOutTime = new();

        public readonly Queue<long> timeOutTimerIds = new();

        public readonly Dictionary<long, TimerAction> timerActions = new();

        public long idGenerator;

        // 记录最小时间，不用每次都去MultiMap取第一个值
        public long minTime = long.MaxValue;

        private void Awake()
        {
        }

        private void Update()
        {
            if (this.timeId.Count == 0)
            {
                return;
            }

            long timeNow = this.GetNow();

            if (timeNow < this.minTime)
            {
                return;
            }

            foreach (var kv in this.timeId)
            {
                long k = kv.Key;
                if (k > timeNow)
                {
                    this.minTime = k;
                    break;
                }

                this.timeOutTime.Enqueue(k);
            }

            while (this.timeOutTime.Count > 0)
            {
                long time = this.timeOutTime.Dequeue();
                List<long> list = this.timeId[time];
                for (int i = 0; i < list.Count; ++i)
                {
                    long timerId = list[i];
                    this.timeOutTimerIds.Enqueue(timerId);
                }
                this.timeId.Remove(time);
            }

            if (this.timeId.Count == 0)
            {
                this.minTime = long.MaxValue;
            }

            while (this.timeOutTimerIds.Count > 0)
            {
                long timerId = this.timeOutTimerIds.Dequeue();

                if (!this.timerActions.Remove(timerId, out TimerAction timerAction))
                {
                    continue;
                }

                this.Run(timerId, ref timerAction);
            }
        }

        private long GetId()
        {
            return ++this.idGenerator;
        }

        private long GetNow()
        {
            return TimeInfo.Instance.ServerFrameTime();
        }

        private void Run(long timerId, ref TimerAction timerAction)
        {
            switch (timerAction.TimerClass)
            {
                case TimerClass.OnceTimer:
                {
                    EventSystem.Instance.Invoke(timerAction.Type, new TimerCallback() { Args = timerAction.Object });
                    break;
                }
                case TimerClass.OnceWaitTimer:
                {
                    ETTask tcs = timerAction.Object as ETTask;
                    tcs.SetResult();
                    break;
                }
                case TimerClass.RepeatedTimer:
                {
                    long timeNow = this.GetNow();
                    timerAction.StartTime = timeNow;
                    this.AddTimer(timerId, ref timerAction);
                    EventSystem.Instance.Invoke(timerAction.Type, new TimerCallback() { Args = timerAction.Object });
                    break;
                }
            }
        }

        private void AddTimer(long timerId, ref TimerAction timer)
        {
            long tillTime = timer.StartTime + timer.Time;
            this.timeId.Add(tillTime, timerId);
            this.timerActions.Add(timerId, timer);
            if (tillTime < this.minTime)
            {
                this.minTime = tillTime;
            }
        }

        public bool Remove(ref long id)
        {
            long i = id;
            id = 0;
            return this.Remove(i);
        }

        private bool Remove(long id)
        {
            if (id == 0)
            {
                return false;
            }

            if (!this.timerActions.Remove(id, out TimerAction _))
            {
                return false;
            }
            return true;
        }

        public async ETTask WaitTillAsync(long tillTime)
        {
            long timeNow = this.GetNow();
            if (timeNow >= tillTime)
            {
                return;
            }

            ETTask tcs = ETTask.Create(true);
            long timerId = this.GetId();
            TimerAction timer = new(TimerClass.OnceWaitTimer, timeNow, tillTime - timeNow, 0, tcs);
            this.AddTimer(timerId, ref timer);

            void CancelAction()
            {
                if (this.Remove(timerId))
                {
                    tcs.SetResult();
                }
            }

            ETCancellationToken cancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();
            try
            {
                cancellationToken?.Add(CancelAction);
                await tcs;
            }
            finally
            {
                cancellationToken?.Remove(CancelAction);
            }
        }

        public async ETTask WaitFrameAsync()
        {
            await this.WaitAsync(1);
        }

        public async ETTask WaitAsync(long time)
        {
            if (time == 0)
            {
                return;
            }

            long timeNow = this.GetNow();

            ETTask tcs = ETTask.Create(true);
            long timerId = this.GetId();
            TimerAction timer = new (TimerClass.OnceWaitTimer, timeNow, time, 0, tcs);
            this.AddTimer(timerId, ref timer);

            void CancelAction()
            {
                if (this.Remove(timerId))
                {
                    tcs.SetResult();
                }
            }

            ETCancellationToken cancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();
            try
            {
                cancellationToken?.Add(CancelAction);
                await tcs;
            }
            finally
            {
                cancellationToken?.Remove(CancelAction);
            }
        }

        // 用这个优点是可以热更，缺点是回调式的写法，逻辑不连贯。WaitTillAsync不能热更，优点是逻辑连贯。
        // wait时间短并且逻辑需要连贯的建议WaitTillAsync
        // wait时间长不需要逻辑连贯的建议用NewOnceTimer
        public long NewOnceTimer(long tillTime, int type, object args)
        {
            long timeNow = this.GetNow();
            if (tillTime < timeNow)
            {
                Log.Error($"new once time too small: {tillTime}");
            }
            long timerId = this.GetId();
            TimerAction timer = new (TimerClass.OnceTimer, timeNow, tillTime - timeNow, type, args);
            this.AddTimer(timerId, ref timer);
            return timerId;
        }

        public long NewFrameTimer(int type, object args)
        {
        #if DOTNET
            return this.NewRepeatedTimerInner(100, type, args);
        #else
            return this.NewRepeatedTimerInner(0, type, args);
        #endif
        }

        /// <summary>
        /// 创建一个RepeatedTimer
        /// </summary>
        private long NewRepeatedTimerInner(long time, int type, object args)
        {
        #if DOTNET
            if (time < 100)
            {
                throw new Exception($"repeated timer < 100, timerType: time: {time}");
            }
        #endif

            long timeNow = this.GetNow();
            long timerId = this.GetId();
            TimerAction timer = new (TimerClass.RepeatedTimer, timeNow, time, type, args);

            // 每帧执行的不用加到timerId中，防止遍历
            this.AddTimer(timerId, ref timer);
            return timerId;
        }

        public long NewRepeatedTimer(long time, int type, object args)
        {
            if (time < 100)
            {
                Log.Error($"time too small: {time}");
                return 0;
            }

            return this.NewRepeatedTimerInner(time, type, args);
        }

        public class TimerComponent_AwakeSystem: AwakeSystem<TimerComponent>
        {
            protected override void Awake(TimerComponent self)
            {
                self.Awake();
            }
        }

        public class TimerComponent_UpdateSystem: UpdateSystem<TimerComponent>
        {
            protected override void Update(TimerComponent self)
            {
                self.Update();
            }
        }

    }
}