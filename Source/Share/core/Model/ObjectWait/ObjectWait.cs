using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

namespace ET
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
        private ETTask<K> tcs;

        public ResultCallback()
        {
            this.tcs = ETTask<K>.Create(true);
        }

        public bool IsDisposed
        {
            get
            {
                return this.tcs == null;
            }
        }

        public ETTask<K> Task => this.tcs;

        public void SetResult(K k)
        {
            var t = tcs;
            this.tcs = null;
            t.SetResult(k);
        }

        public void SetResult()
        {
            var t = tcs;
            this.tcs = null;
            t.SetResult(new K() { Error = WaitTypeError.Destroy });
        }
    }

    [EnableMethod]
    [ComponentOf]
    public partial class ObjectWait: Entity, IAwake, IDestroy
    {
        public Dictionary<Type, object> tcss = new Dictionary<Type, object>();

        private void Awake()
        {
            this.tcss.Clear();
        }

        private void Destroy()
        {
            foreach (object v in this.tcss.Values.ToArray())
            {
                ((IDestroyRun) v).SetResult();
            }
        }

        public async ETTask<T> Wait<T>() where T : struct, IWaitType
        {
            ResultCallback<T> tcs = new ResultCallback<T>();
            ETCancellationToken cancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();
            this.tcss.Add(typeof (T), tcs);

            void CancelAction()
            {
                this.Notify(new T() { Error = WaitTypeError.Cancel });
            }

            T ret;
            try
            {
                cancellationToken?.Add(CancelAction);
                ret = await tcs.Task;
            }
            finally
            {
                cancellationToken?.Remove(CancelAction);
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

        public class ObjectWait_AwakeSystem: AwakeSystem<ObjectWait>
        {
            protected override void Awake(ObjectWait self)
            {
                self.Awake();
            }
        }

        public class ObjectWait_DestroySystem: DestroySystem<ObjectWait>
        {
            protected override void Destroy(ObjectWait self)
            {
                self.Destroy();
            }
        }

    }
}