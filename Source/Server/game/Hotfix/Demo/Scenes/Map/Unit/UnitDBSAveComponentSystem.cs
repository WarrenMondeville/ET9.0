using System;

namespace ET.Server
{
    [FriendOf(typeof(UnitDBSAveComponent))]
    public class UnitDBSAveComponentAwakeSystem: AwakeSystem<UnitDBSAveComponent>
    {
        protected override void Awake(UnitDBSAveComponent self)
        {
            // 正式项目应为5-10min
            self.Timer = self.Root().GetComponent<TimerComponent>().NewRepeatedTimer(10000, TimerInvokeType.SaveChangeDBData, self);
        }
    }

    [FriendOf(typeof(UnitDBSAveComponent))]
    public class UnitDBSAveComponentDestroySystem: DestroySystem<UnitDBSAveComponent>
    {
        protected override void Destroy(UnitDBSAveComponent self)
        {
            self.Root().GetComponent<TimerComponent>().Remove(ref self.Timer);
        }
    }

    [Invoke(TimerInvokeType.SaveChangeDBData)]
    public class UnitDBSAveComponentTimmer: ATimer<UnitDBSAveComponent>
    {
        protected override void Run(UnitDBSAveComponent t)
        {
            try
            {
                if (t.IsDisposed || t.Parent == null)
                {
                    return;
                }
                t?.SaveChange();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }
    }

    public static class UnitDBSAveComponentSystem
    {
        public static void AddChange(this UnitDBSAveComponent self, Type t)
        {
            self.EntitychangeTypeSet.Add(t);
        }

        public static void SaveChange(this UnitDBSAveComponent self)
        {
            if (self.EntitychangeTypeSet.Count <= 0)
            {
                return;
            }

            Unit unit = self.GetParent<Unit>();
            Other2UnitCache_AddOrUpdateUnit message = Other2UnitCache_AddOrUpdateUnit.Create().With(__m => { __m.UnitId = unit.Id; });
            message.EntityTypes.Add(unit.GetType().FullName);
            message.EntityBytes.Add(MongoHelper.Serialize(unit));

            foreach (Type type in self.EntitychangeTypeSet)
            {
                Entity entity = unit.GetComponent(type);
                if (entity == null || entity.IsDisposed)
                {
                    continue;
                }
                Log.Debug($"save changed entity data: {type.FullName}");
                message.EntityTypes.Add(type.FullName);
                message.EntityBytes.Add(MongoHelper.Serialize(entity));
            }
            self.EntitychangeTypeSet.Clear();
            ActorId actorId = StartSceneConfigCategory.Instance.GetUnitCacheConfig(unit.Id).ActorId;
            unit.Root().GetComponent<MessageSender>().Call(actorId, message).NoContext();
        }
    }
}
