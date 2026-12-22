using System;
namespace ET
{
    // 刚accept的session只持续5秒，必须通过验证，否则断开
    public partial class SessionAcceptTimeoutComponent: Entity, IAwake, IDestroy
    {
        public long Timer;

                [Invoke(TimerCoreInvokeType.SessionAcceptTimeout)]
                public class SessionAcceptTimeout: ATimer<SessionAcceptTimeoutComponent>
                {
                    protected override void Run(SessionAcceptTimeoutComponent self)
                    {
                        try
                        {
                            self.Parent.Dispose();
                        }
                        catch (Exception e)
                        {
                            Log.Error($"move timer error: {self.Id}\n{e}");
                        }
                    }
                }

        public void Awake()
        {
            this.Timer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 5000, TimerCoreInvokeType.SessionAcceptTimeout, this);
        }

        public void Destroy()
        {
            this.Root().GetComponent<TimerComponent>()?.Remove(ref this.Timer);
        }



    }
}