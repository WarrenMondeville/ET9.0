using System.Collections.Generic;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class GateSessionKeyComponent : Entity, IAwake
    {
        public readonly Dictionary<long, string> sessionKey = new();

        public void Add(long key, string account)
        {
            this.sessionKey.Add(key, account);
            this.TimeoutRemoveKey(key).NoContext();
        }

        public string Get(long key)
        {
            string account = null;
            this.sessionKey.TryGetValue(key, out account);
            return account;
        }

        public void Remove(long key)
        {
            this.sessionKey.Remove(key);
        }

        private async ETTask TimeoutRemoveKey(long key)
        {
            await this.Root().GetComponent<TimerComponent>().WaitAsync(20000);
            this.sessionKey.Remove(key);
        }
    }
}