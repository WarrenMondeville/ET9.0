using Cysharp.Threading.Tasks;
using System;
namespace Lemon.Server
{
    public partial class AccountCheckOutTimeNode:Entity,IAwake<long>,IDestroy
    {
        public long Timer = 0;
        public long AccountId = 0;

            [Invoke(TimerInvokeType.AccountSessionChekOutTime)]
            public class AccountSessionCheckOutTimer: ATimer<AccountCheckOutTimeNode>
            {
                protected override void Run(AccountCheckOutTimeNode t)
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
            this.Root().GetNode<TimerNode>().Remove(ref this.Timer);
            this.Timer = this.Root().GetNode<TimerNode>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 600000, TimerInvokeType.AccountSessionChekOutTime, this);
        }

        public void Destroy()
        {
            this.AccountId = 0;
            this.Root().GetNode<TimerNode>().Remove(ref this.Timer);
        }

        public void DeleteSession()
        {
            Session session = this.GetParent<Session>();
            long sessionInstanceId = session.Root().GetNode<AccountSessionsNode>().Get(this.AccountId);
            if (session.InstanceId == sessionInstanceId)
            {
                session.Root().GetNode<AccountSessionsNode>().Remove(this.AccountId);
            }

            session?.Send(A2C_Disconnect.Create().With(__m => { __m.Error = 1; }));
            if (session != null)
            {
                session.Disconnect().Forget();
            }
        }


    }
}
