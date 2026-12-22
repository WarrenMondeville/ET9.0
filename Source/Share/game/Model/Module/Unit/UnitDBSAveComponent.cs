using System;
using System.Collections.Generic;

namespace ET
{
    public partial class UnitDBSAveComponent:Entity,IAwake,IDestroy
    {

        //hashset所有的值唯一,不能重复
        public HashSet<Type> EntitychangeTypeSet { get; } = new HashSet<Type>();

        public long Timer;
    }
}
