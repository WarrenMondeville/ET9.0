using System;
namespace ET.Server
{
    public partial class AccountCheckOutTimeComponent:Entity,IAwake<long>,IDestroy
    {
        public long Timer = 0;
        public long AccountId = 0;

            [Invoke(TimerInvokeType.AccountSessionChekOutTime)]
            public class AccountSessionCheckOutTimer: ATimer<AccountCheckOutTimeComponent>
            {
                protected override void Run(AccountCheckOutTimeComponent t)
                {
                    try
                    {
                        t.DeleteSession();
                    }
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                }
            }

        public void Awake(long accountId)
        {
            this.AccountId = accountId;
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
            this.Timer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 600000, TimerInvokeType.AccountSessionChekOutTime, this);
        }

        public void Destroy()
        {
            this.AccountId = 0;
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
        }

        public void DeleteSession()
        {
            Session session = this.GetParent<Session>();
            long sessionInstanceId = session.Root().GetComponent<AccountSessionsComponent>().Get(this.AccountId);
            if (session.InstanceId == sessionInstanceId)
            {
                session.Root().GetComponent<AccountSessionsComponent>().Remove(this.AccountId);
            }

            session?.Send(A2C_Disconnect.Create().With(__m => { __m.Error = 1; }));
            session?.Disconnect().NoContext();
        }


    }
}
