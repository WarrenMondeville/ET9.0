using System;
using System.Collections.Generic;

namespace ET.Client
{
    [ComponentOf(typeof(Scene))]
    public class AdventureComponent:Entity,IAwake,IDestroy
    {
        public long Battletimer = 0;
        public int Round = 0;
        public List<long> EnemyIdList = new List<long>();
        public List<long> AliveEnemyIdList = new List<long>();
        public SRandom Random { get; set; }
    }
}