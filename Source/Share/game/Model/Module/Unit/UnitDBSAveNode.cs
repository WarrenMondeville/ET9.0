using System;
using System.Collections.Generic;

namespace Lemon
{
    public partial class UnitDBSAveNode: Entity
    {

        //hashset所有的值唯一,不能重复
        public HashSet<Type> EntitychangeTypeSet { get; } = new HashSet<Type>();

        public long Timer;
    }
}
