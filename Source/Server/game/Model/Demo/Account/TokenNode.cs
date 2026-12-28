using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    public partial class TokenNode:Entity
    {
        public readonly Dictionary<long, string> TokenDictionary = new Dictionary<long, string>();
         

        public void Add(long key, string token)
        {
            this.Remove(key);
            this.TokenDictionary.Add(key, token);
            this.TimeOutRemoveKey(key, token).Forget();
        }

        public string Get(long key)
        {
            string value = null;
            this.TokenDictionary.TryGetValue(key, out value);
            return value;
        }

        public void Remove(long key)
        {
            if (this.TokenDictionary.ContainsKey(key))
            {
                this.TokenDictionary.Remove(key);
            }
        }

        private async UniTask TimeOutRemoveKey(long key, string tokenKey)
        {
            await this.Root().GetNode<TimerNode>().WaitAsync(600000);
            string onlineToken = this.Get(key);
            if (!string.IsNullOrEmpty(onlineToken) && onlineToken == tokenKey)
            {
                this.Remove(key);
            }
        }
    }
}