using MongoDB.Driver.Linq;

namespace ET.Server
{

    [FriendOf(typeof(LoginInfoRecordComponent))]
    public class LoginInfoRecordComponentDestroySystem: DestroySystem<LoginInfoRecordComponent>
    {
        protected override void Destroy(LoginInfoRecordComponent self)
        {
            self.AccountInfoRecordDic.Clear();
        }
    }
    [FriendOf(typeof(LoginInfoRecordComponent))]
    public static class LoginInfoRecordComponentSystem
    {
        public static void Add(this LoginInfoRecordComponent self, long key, int value)
        {
            if (self.AccountInfoRecordDic.ContainsKey(key))
            {
                self.AccountInfoRecordDic[key] = value;
            }
            self.AccountInfoRecordDic.Add(key,value);
        }

        public static void Remove(this LoginInfoRecordComponent self, long key)
        {
            if (self.AccountInfoRecordDic.ContainsKey(key))
            {
                self.AccountInfoRecordDic.Remove(key);
            }
        }
        public static int Get(this LoginInfoRecordComponent self, long key)
        {
            if (!self.AccountInfoRecordDic.TryGetValue(key,out int value))
            {
                return -1;
            }
            return value;
        }
        public static bool IsExit(this LoginInfoRecordComponent self, long key)
        {
            return self.AccountInfoRecordDic.ContainsKey(key);
        }
        
    }
}