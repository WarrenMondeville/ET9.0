using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    public partial class GateSessionKeyNode : Entity
    {
        public readonly Dictionary<long, string> sessionKey = new();

        public void Add(long key, string account)
        {
            this.sessionKey.Add(key, account);
            this.TimeoutRemoveKey(key).Forget();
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

        private async UniTask TimeoutRemoveKey(long key)
        {
            await this.Root().GetNode<TimerNode>().WaitAsync(20000);
            this.sessionKey.Remove(key);
        }
    }
}