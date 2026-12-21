using System.Collections.Generic;

namespace ET.Server
{
    public class AdventureCheckComponent:Entity,IAwake,IDestroy
    {
        //public List<int> EnemyIdList = new List<int>();
        //public List<int> EnemyHpList = new List<int>();
        //public List<int> EnemyDamageList = new List<int>();
        //public int Round = 0;
        //public int MonsterTotalDamage = 0;
        //public int UnitTotalDamage = 0;
        //public int TotalMonsterHp = 0;

        public List<long> EnemyIdList = new List<long>();
        public List<long> CacheEnemyIdList = new List<long>();
        public int AnimationTotalTime = 0;
        public SRandom Random = null;

    }
    
    
}