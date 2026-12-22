using System.Collections.Generic;

namespace ET.Server
{
    public partial class AccountSessionsComponent:Entity,IDestroy
    {
        public Dictionary<long, long> AccountSessionDictionary = new Dictionary<long, long>();

        public void Destroy()
        {
            this.AccountSessionDictionary.Clear();
        }

        public long Get(long accountId)
        {
            if (!this.AccountSessionDictionary.TryGetValue(accountId, out long instanceId))
            {
                return 0;
            }

            return instanceId;
        }

        public void Add(long accountId, long sessionInstanceId)
        {
            if (this.AccountSessionDictionary.ContainsKey(accountId))
            {
                this.AccountSessionDictionary[accountId] = sessionInstanceId;
                return;
            }
            this.AccountSessionDictionary.Add(accountId,sessionInstanceId);
        }

        public void Remove(long accountId)
        {
            if (this.AccountSessionDictionary.ContainsKey(accountId))
            {
                this.AccountSessionDictionary.Remove(accountId);
            }

        }

    }
}