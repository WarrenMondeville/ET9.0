using System;
using System.Collections.Generic;

namespace ET.Server
{
    public static class UnitCacheHelper
    {
        private static ActorId GetUnitCacheActorId(long unitId)
        {
            return StartSceneConfigCategory.Instance.GetUnitCacheConfig(unitId).ActorId;
        }

        // 保存或者更新玩家缓存
        public static async ETTask AddOrUpdateUnitCache<T>(this T self) where T : Entity, IUnitCache
        {
            Other2UnitCache_AddOrUpdateUnit message = Other2UnitCache_AddOrUpdateUnit.Create().With(__m => { __m.UnitId = self.Id; });
            message.EntityTypes.Add(typeof(T).FullName);
            message.EntityBytes.Add(MongoHelper.Serialize(self));
            await self.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(self.Id), message);
        }

        // 获取玩家缓存
        public static async ETTask<Unit> GetUnitCache(Scene scene, long unitId)
        {
            Other2UnitCache_GetUnit message = Other2UnitCache_GetUnit.Create().With(__m => { __m.UnitId = unitId; });
            UnitCache2Other_GetUnit queryUnit = (UnitCache2Other_GetUnit) await scene.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(unitId), message);
            if (queryUnit.Error != ErrorCode.ERR_Success || queryUnit.EntityList.Count <= 0)
            {
                return null;
            }

            int indexOf = queryUnit.ComponentNameList.IndexOf(nameof(Unit));
            if (indexOf < 0 || indexOf >= queryUnit.EntityList.Count)
            {
                return null;
            }
            Unit unit = MongoHelper.Deserialize<Unit>(queryUnit.EntityList[indexOf]);
            if (unit == null)
            {
                return null;
            }
            scene.GetComponent<UnitComponent>().AddChild(unit);
            scene.GetComponent<UnitComponent>().Add(unit);
            return unit;
        }

        // 获取玩家组件缓存
        public static async ETTask<T> GetUnitComponentCache<T>(Scene scene, long unitId) where T : Entity, IUnitCache
        {
            Other2UnitCache_GetUnit message = Other2UnitCache_GetUnit.Create().With(__m => { __m.UnitId = unitId; });
            message.ComponnetNameList.Add(typeof(T).Name);
            UnitCache2Other_GetUnit queryUnit = (UnitCache2Other_GetUnit) await scene.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(unitId), message);
            if (queryUnit.Error == ErrorCode.ERR_Success && queryUnit.EntityList.Count > 0)
            {
                return queryUnit.EntityList[0] as T;
            }
            return null;
        }

        // 删除玩家缓存
        public static async ETTask DeleteUnitCache(Scene scene, long unitId)
        {
            Other2UnitCache_DeleteUnit message = Other2UnitCache_DeleteUnit.Create().With(__m => { __m.UnitId = unitId; });
            await scene.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(unitId), message);
        }

        public static void AddOrUpdateUnitAllCache(Unit unit)
        {
            Other2UnitCache_AddOrUpdateUnit message = Other2UnitCache_AddOrUpdateUnit.Create().With(__m => { __m.UnitId = unit.Id; });
            message.EntityTypes.Add(unit.GetType().FullName);
            message.EntityBytes.Add(MongoHelper.Serialize(unit));

            foreach (Entity value in unit.Components.Values)
            {
                if (value is not IUnitCache)
                {
                    continue;
                }
                Type type = value.GetType();
                message.EntityTypes.Add(type.FullName);
                message.EntityBytes.Add(MongoHelper.Serialize(value));
            }
            unit.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(unit.Id), message).NoContext();
        }

        public static void AddOrUpdateUnitCache(this Entity self, string typeName, byte[] bytes)
        {
            Other2UnitCache_AddOrUpdateUnit message = Other2UnitCache_AddOrUpdateUnit.Create().With(__m => { __m.UnitId = self.Id; });
            message.EntityTypes.Add(typeName);
            message.EntityBytes.Add(bytes);
            self.Root().GetComponent<MessageSender>().Call(GetUnitCacheActorId(self.Id), message).NoContext();
        }
    }
}
