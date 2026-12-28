using System;
using System.Collections.Generic;

namespace Lemon
{
    /// <summary>
    /// 帧同步实体的组件/子实体 key。
    ///
    /// 普通 Entity 用的是 TypeHandle（进程内唯一但每次运行都不同），帧同步要求
    /// 客户端与服务端对同一实体算出同一个 key（LSWorld 快照要逐字节比对 hash），
    /// 所以这里按 Type.FullName 做稳定 hash，并做重复检测。
    /// </summary>
    public static class LSEntityTypeHash
    {
        private static readonly Dictionary<Type, long> cache = new();

        private static readonly DoubleMap<Type, long> map = new();

        public static long Get(Type type)
        {
            if (cache.TryGetValue(type, out long hash))
            {
                return hash;
            }

            hash = type.FullName.GetLongHashCode();
            Type sameHashType = map.GetKeyByValue(hash);
            if (sameHashType != null && sameHashType != type)
            {
                throw new Exception($"LSEntityTypeHash collision: {type.FullName} {sameHashType.FullName}");
            }

            map.Add(type, hash);
            cache.Add(type, hash);
            return hash;
        }
    }
}
