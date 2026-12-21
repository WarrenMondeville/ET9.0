using System;

namespace ET.Server
{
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

    [FriendOf(typeof(AccountCheckOutTimeComponent))]
    public class AccountCheckOutTimeComponentSystemAwakeSystem: AwakeSystem<AccountCheckOutTimeComponent, long>
    {
        protected override void Awake(AccountCheckOutTimeComponent self, long accountId)
        {
            self.AccountId = accountId;
            self.Root().GetComponent<TimerComponent>().Remove(ref self.Timer);
            self.Timer = self.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 600000, TimerInvokeType.AccountSessionChekOutTime, self);
        }
    }

    [FriendOf(typeof(AccountCheckOutTimeComponent))]
    public class AccountCheckOutTimercomponnetDestroySystem: DestroySystem<AccountCheckOutTimeComponent>
    {
        protected override void Destroy(AccountCheckOutTimeComponent self)
        {
            self.AccountId = 0;
            self.Root().GetComponent<TimerComponent>().Remove(ref self.Timer);
        }
    }

    [FriendOf(typeof (AccountCheckOutTimeComponent))]
    public static class AccountCheckOutTimeComponentSystem
    {
        public static void DeleteSession(this AccountCheckOutTimeComponent self)
        {
            Session session = self.GetParent<Session>();
            long sessionInstanceId = session.Root().GetComponent<AccountSessionsComponent>().Get(self.AccountId);
            if (session.InstanceId == sessionInstanceId)
            {
                session.Root().GetComponent<AccountSessionsComponent>().Remove(self.AccountId);
            }

            session?.Send(A2C_Disconnect.Create().With(__m => { __m.Error = 1; }));
            session?.Disconnect().NoContext();
        }
    }
}