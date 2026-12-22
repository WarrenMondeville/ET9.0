using System.Collections.Generic;
using MongoDB.Driver.Linq;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class LoginInfoRecordComponent:Entity,IAwake,IDestroy
    {
        public Dictionary<long, int> AccountInfoRecordDic = new Dictionary<long, int>();

        private void Destroy()
        {
            this.AccountInfoRecordDic.Clear();
        }

        public void Add(long key, int value)
        {
            if (this.AccountInfoRecordDic.ContainsKey(key))
            {
                this.AccountInfoRecordDic[key] = value;
            }
            this.AccountInfoRecordDic.Add(key,value);
        }

        public void Remove(long key)
        {
            if (this.AccountInfoRecordDic.ContainsKey(key))
            {
                this.AccountInfoRecordDic.Remove(key);
            }
        }

        public int Get(long key)
        {
            if (!this.AccountInfoRecordDic.TryGetValue(key,out int value))
            {
                return -1;
            }
            return value;
        }

        public bool IsExit(long key)
        {
            return this.AccountInfoRecordDic.ContainsKey(key);
        }

        public class LoginInfoRecordComponent_DestroySystem: DestroySystem<LoginInfoRecordComponent>
        {
            protected override void Destroy(LoginInfoRecordComponent self)
            {
                self.Destroy();
            }
        }
    }
}