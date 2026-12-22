using System.Collections.Generic;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class TokenComponent:Entity,IAwake
    {
        public readonly Dictionary<long, string> TokenDictionary = new Dictionary<long, string>();
         

        public void Add(long key, string token)
        {
            this.Remove(key);
            this.TokenDictionary.Add(key, token);
            this.TimeOutRemoveKey(key, token).NoContext();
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

        private async ETTask TimeOutRemoveKey(long key, string tokenKey)
        {
            await this.Root().GetComponent<TimerComponent>().WaitAsync(600000);
            string onlineToken = this.Get(key);
            if (!string.IsNullOrEmpty(onlineToken) && onlineToken == tokenKey)
            {
                this.Remove(key);
            }
        }
    }
}