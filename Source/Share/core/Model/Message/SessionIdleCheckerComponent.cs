using System;
namespace ET
{
    [EnableMethod]
    [ComponentOf(typeof(Session))]
    public partial class SessionIdleCheckerComponent: Entity, IAwake, IDestroy
    {
        public long RepeatedTimer;

        private const int CheckInteral = 2000;

#if UNITY_EDITOR && DEBUG
        public const int SessionTimeoutTime = 400000;
#else
        public const int SessionTimeoutTime = 40000;
#endif

                [Invoke(TimerCoreInvokeType.SessionIdleChecker)]
                public class SessionIdleChecker: ATimer<SessionIdleCheckerComponent>
                {
                    protected override void Run(SessionIdleCheckerComponent self)
                    {
                        try
                        {
                            self.Check();
                        }
                        catch (Exception e)
                        {
                            Log.Error($"session idle checker timer error: {self.Id}\n{e}");
                        }
                    }
                }

        private void Awake()
        {
            this.RepeatedTimer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(CheckInteral, TimerCoreInvokeType.SessionIdleChecker, this);
        }

        private void Destroy()
        {
            this.Root().GetComponent<TimerComponent>()?.Remove(ref this.RepeatedTimer);
        }

        private void Check()
        {
            Session session = this.GetParent<Session>();
            long timeNow = TimeInfo.Instance.ClientNow();

            if (timeNow - session.LastRecvTime < SessionTimeoutTime && timeNow - session.LastSendTime < SessionTimeoutTime)
            {
                return;
            }

            Log.Info($"session timeout: {session.Id} {timeNow} {session.LastRecvTime} {session.LastSendTime} {timeNow - session.LastRecvTime} {timeNow - session.LastSendTime}");
            session.Error = ErrorCode.ERR_SessionSendOrRecvTimeout;

            session.Dispose();
        }

        public class SessionIdleCheckerComponent_AwakeSystem: AwakeSystem<SessionIdleCheckerComponent>
        {
            protected override void Awake(SessionIdleCheckerComponent self)
            {
                self.Awake();
            }
        }

        public class SessionIdleCheckerComponent_DestroySystem: DestroySystem<SessionIdleCheckerComponent>
        {
            protected override void Destroy(SessionIdleCheckerComponent self)
            {
                self.Destroy();
            }
        }

    }
}