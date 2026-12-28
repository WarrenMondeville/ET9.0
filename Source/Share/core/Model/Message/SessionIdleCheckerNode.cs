using System;
namespace Lemon
{
    public partial class SessionIdleCheckerNode: Entity, IAwake, IDestroy
    {
        public long RepeatedTimer;

        private const int CheckInteral = 2000;

#if UNITY_EDITOR && DEBUG
        public const int SessionTimeoutTime = 400000;
#else
        public const int SessionTimeoutTime = 40000;
#endif

                [Invoke(TimerCoreInvokeType.SessionIdleChecker)]
                public class SessionIdleChecker: ATimer<SessionIdleCheckerNode>
                {
                    protected override void Run(SessionIdleCheckerNode self)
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

        public void Awake()
        {
            this.RepeatedTimer = this.Root().GetNode<TimerNode>().NewRepeatedTimer(CheckInteral, TimerCoreInvokeType.SessionIdleChecker, this);
        }

        public void Destroy()
        {
            this.Root().GetNode<TimerNode>()?.Remove(ref this.RepeatedTimer);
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



    }
}