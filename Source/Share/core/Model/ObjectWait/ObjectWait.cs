using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lemon
{
    public static class WaitTypeError
    {
        public const int Success = 0;
        public const int Destroy = 1;
        public const int Cancel = 2;
        public const int Timeout = 3;
    }
    
    public interface IWaitType
    {
        int Error
        {
            get;
            set;
        }
    }
    
    
    public interface IDestroyRun
    {
        void SetResult();
    }
    
    public class ResultCallback<K>: Object, IDestroyRun where K : struct, IWaitType
    {
        private UniTaskCompletionSource<K> tcs;

        public ResultCallback()
        {
            this.tcs = new UniTaskCompletionSource<K>();
        }

        public bool IsDisposed
        {
            get
            {
                return this.tcs == null;
            }
        }

        public UniTask<K> Task => this.tcs.Task;

        public void SetResult(K k)
        {
            var t = tcs;
            this.tcs = null;
            t.TrySetResult(k);
        }

        public void SetResult()
        {
            var t = tcs;
            this.tcs = null;
            t.TrySetResult(new K() { Error = WaitTypeError.Destroy });
        }
    }

    public partial class ObjectWait: Entity, IAwake, IDestroy
    {
        public Dictionary<Type, object> tcss = new Dictionary<Type, object>();

        public void Awake()
        {
            this.tcss.Clear();
        }

        public void Destroy()
        {
            foreach (object v in this.tcss.Values.ToArray())
            {
                ((IDestroyRun) v).SetResult();
            }
        }

        public async UniTask<T> Wait<T>(CancellationToken cancellationToken = default) where T : struct, IWaitType
        {
            ResultCallback<T> tcs = new ResultCallback<T>();
            UniTask<T> waitTask = tcs.Task;
            // 先登记再等待，避免 Notify 先到导致通知丢失（例如 EnterGame 的响应晚于场景切换完成）。
            this.tcss.Add(typeof(T), tcs);
            void CancelAction()
            {
                this.Notify(new T() { Error = WaitTypeError.Cancel });
            }

            CancellationTokenRegistration registration = cancellationToken.Register(CancelAction);
            T ret;
            try
            {
                ret = await waitTask;
            }
            finally
            {
                registration.Dispose();
                if (this.tcss.TryGetValue(typeof(T), out object current) && ReferenceEquals(current, tcs))
                {
                    this.tcss.Remove(typeof(T));
                }
            }
            return ret;
        }

        public void Notify<T>(T obj) where T : struct, IWaitType
        {
            Type type = typeof (T);
            if (!this.tcss.TryGetValue(type, out object tcs))
            {
                return;
            }

            this.tcss.Remove(type);
            ((ResultCallback<T>) tcs).SetResult(obj);
        }



    }
}