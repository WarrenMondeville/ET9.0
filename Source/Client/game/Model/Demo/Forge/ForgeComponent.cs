using System.Collections.Generic;
using ET.EventType;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif


namespace ET.Client
{
    //[ChildType(typeof (Production))]
    [EnableMethod]
    [FriendOf(typeof(Production))]
    [ComponentOf(typeof(Scene))]
    public partial class ForgeComponent: Entity, IAwake, IDestroy
#if SERVER
            , IDeserialize, ITransfer, IUnitCache
#endif
    {
#if SERVER
        [BsonIgnore]
#endif
        public Dictionary<long, long> ProductionTimedic = new Dictionary<long, long>();

        //生产队列
#if SERVER
        [BsonIgnore]
#endif
        public List<EntityRef<Production>> Productions = new List<EntityRef<Production>>();

    [Invoke(TimerInvokeType.MakeQueueOver)]
    public class MakequeueOverTimer: ATimer<ForgeComponent>
    {
        protected override void Run(ForgeComponent t)
        {
            EventSystem.Instance.Publish(t.Root(),new MakeQueueOver(){ClientScene = t.Root()});
        }
    }

        private void Awake()
        {

        }

        private void Destroy()
        {

        }

        public void AddOrUpdateProductionQueue(ProductionProto productionProto)
        {
    Production production = this.GetProductionById(productionProto.Id);

    if (production == null)
    {
        production = this.AddChild<Production>();
        this.Productions.Add(production);
    }

    production.FromMessage(productionProto);

    if (this.ProductionTimedic.TryGetValue(production.Id, out long timeId))
    {
        this.Root().GetComponent<TimerComponent>().Remove(ref timeId);
        this.ProductionTimedic.Remove(production.Id);
    }

    if (production.IsMakingState() && !production.IsMakingTimeOver())
    {
        Log.Debug($"启动一个定时器:{production.TargetTime}");
        timeId = this.Root().GetComponent<TimerComponent>().NewOnceTimer(production.TargetTime, TimerInvokeType.MakeQueueOver, this);
        this.ProductionTimedic.Add(production.Id, timeId);
    }
    EventSystem.Instance.Publish(this.Root(),new MakeQueueOver() { ClientScene = this.Root() });
        }

        public Production GetProductionById(long productionId)
        {
    for (int i = 0; i < this.Productions.Count; i++)
    {
        if (this.Productions[i].Entity.Id == productionId)
        {
            return this.Productions[i].Entity;
        }
    }

    return null;
        }

        public Production GetProductionByIndex(int index)
        {
    for (int i = 0; i < this.Productions.Count; i++)
    {
        if (i == index)
        {
            return this.Productions[i].Entity;
        }
    }

    return null;
        }

        public bool IsExistMakeQueueOver()
        {
    foreach (EntityRef<Production> productionRef in this.Productions)
    {
        Production production = productionRef.Entity;
        if (production.IsMakingTimeOver() && production.IsMakingState())
        {
            return true;
        }
    }
    return false;
        }

        public int GetMakingProductionQueueCount()
        {
    int count = 0;
    for (int i = 0; i < this.Productions.Count; i++)
    {
        if (this.Productions[i].Entity.IsMakingState())
        {
            count++ ;
        }
    }
    return count;
        }

        public class ForgeComponent_AwakeSystem: AwakeSystem<ForgeComponent>
        {
            protected override void Awake(ForgeComponent self)
            {
                self.Awake();
            }
        }

        public class ForgeComponent_DestroySystem: DestroySystem<ForgeComponent>
        {
            protected override void Destroy(ForgeComponent self)
            {
                self.Destroy();
            }
        }

    }
}
