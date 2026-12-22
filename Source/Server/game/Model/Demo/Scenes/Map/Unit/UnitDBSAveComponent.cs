using System;
using System.Collections.Generic;
using ET.Server;

namespace ET
{
    public partial class UnitDBSAveComponent: IAwake, IDestroy
    {
        public void Awake()
        {
            // 正式项目应为5-10min
            this.Timer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(10000, TimerInvokeType.SaveChangeDBData, this);
        }

        public void Destroy()
        {
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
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



        public void AddChange(Type t)
        {
            this.EntitychangeTypeSet.Add(t);
        }

        public void SaveChange()
        {
            if (this.EntitychangeTypeSet.Count <= 0)
            {
                return;
            }

            Unit unit = this.GetParent<Unit>();
            Other2UnitCache_AddOrUpdateUnit message = Other2UnitCache_AddOrUpdateUnit.Create().With(__m => { __m.UnitId = unit.Id; });
            message.EntityTypes.Add(unit.GetType().FullName);
            message.EntityBytes.Add(MongoHelper.Serialize(unit));

            foreach (Type type in this.EntitychangeTypeSet)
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
            this.EntitychangeTypeSet.Clear();
            ActorId actorId = StartSceneConfigCategory.Instance.GetUnitCacheConfig(unit.Id).ActorId;
            unit.Root().GetComponent<MessageSender>().Call(actorId, message).NoContext();
        }
    
    }
}
