using ET.EventType;

namespace ET.Client
{
    [Invoke(TimerInvokeType.MakeQueueOver)]
    public class MakequeueOverTimer: ATimer<ForgeComponent>
    {
        protected override void Run(ForgeComponent t)
        {
            EventSystem.Instance.Publish(t.Root(),new MakeQueueOver(){ClientScene = t.Root()});
        }
    }

    [FriendOf(typeof(ForgeComponent))]
    public class ForgeComponentAwakeSystem: AwakeSystem<ForgeComponent>
    {
        protected override void Awake(ForgeComponent self)
        {
            
        }
    }

    [FriendOf(typeof(ForgeComponent))]
    public class ForgeComponentDestroySystem: DestroySystem<ForgeComponent>
    {
        protected override void Destroy(ForgeComponent self)
        {
            
        }
    }

    [FriendOf(typeof (ForgeComponent))]
    [FriendOf(typeof (Production))]
    public static class ForgeComponentSystem
    {
        public static void AddOrUpdateProductionQueue(this ForgeComponent self, ProductionProto productionProto)
        {
            Production production = self.GetProductionById(productionProto.Id);

            if (production == null)
            {
                production = self.AddChild<Production>();
                self.Productions.Add(production);
            }

            production.FromMessage(productionProto);

            if (self.ProductionTimedic.TryGetValue(production.Id, out long timeId))
            {
                self.Root().GetComponent<TimerComponent>().Remove(ref timeId);
                self.ProductionTimedic.Remove(production.Id);
            }

            if (production.IsMakingState() && !production.IsMakingTimeOver())
            {
                Log.Debug($"启动一个定时器:{production.TargetTime}");
                timeId = self.Root().GetComponent<TimerComponent>().NewOnceTimer(production.TargetTime, TimerInvokeType.MakeQueueOver, self);
                self.ProductionTimedic.Add(production.Id, timeId);
            }
            EventSystem.Instance.Publish(self.Root(),new MakeQueueOver() { ClientScene = self.Root() });
        }

        public static Production GetProductionById(this ForgeComponent self, long productionId)
        {
            for (int i = 0; i < self.Productions.Count; i++)
            {
                if (self.Productions[i].Entity.Id == productionId)
                {
                    return self.Productions[i].Entity;
                }
            }

            return null;
        }
        
        public static Production GetProductionByIndex(this ForgeComponent self, int index)
        {
            for (int i = 0; i < self.Productions.Count; i++)
            {
                if (i == index)
                {
                    return self.Productions[i].Entity;
                }
            }

            return null;
        }

        public static bool IsExistMakeQueueOver(this ForgeComponent self)
        {
            foreach (EntityRef<Production> productionRef in self.Productions)
            {
                Production production = productionRef.Entity;
                if (production.IsMakingTimeOver() && production.IsMakingState())
                {
                    return true;
                }
            }
            return false;
        }
        public static int  GetMakingProductionQueueCount(this ForgeComponent self)
        {
            int count = 0;
            for (int i = 0; i < self.Productions.Count; i++)
            {
                if (self.Productions[i].Entity.IsMakingState())
                {
                    count++ ;
                }
            }
            return count;
        }
        
    }
}
