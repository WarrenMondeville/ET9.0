using System;
namespace ET
{
    // 客户端挂在ClientScene上，服务端挂在Unit上
    [EnableMethod]
    [FriendOf(typeof(AIDispatcherComponent))]
    [ComponentOf(typeof(Scene))]
    public partial class AIComponent: Entity, IAwake<int>, IDestroy
    {
        public int AIConfigId;
        
        public ETCancellationToken CancellationToken;

        public long Timer;

        public int Current;

                [Invoke(TimerInvokeType.AITimer)]
                public class AITimer: ATimer<AIComponent>
                {
                    protected override void Run(AIComponent self)
                    {
                        try
                        {
                            self.Check();
                        }
                        catch (Exception e)
                        {
                            Log.Error($"move timer error: {self.Id}\n{e}");
                        }
                    }
                }

        private void Awake(int aiConfigId)
        {
            this.AIConfigId = aiConfigId;
            this.Timer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(1000, TimerInvokeType.AITimer, this);
        }

        private void Destroy()
        {
            this.Root().GetComponent<TimerComponent>()?.Remove(ref this.Timer);
            this.CancellationToken?.Cancel();
            this.CancellationToken = null;
            this.Current = 0;
        }

        private void Check()
        {
            Fiber fiber = this.Fiber();
            if (this.Parent == null)
            {
                fiber.Root.GetComponent<TimerComponent>().Remove(ref this.Timer);
                return;
            }

            var oneAI = AIConfigCategory.Instance.AIConfigs[this.AIConfigId];

            foreach (AIConfig aiConfig in oneAI)
            {

                AAIHandler aaiHandler = AIDispatcherComponent.Instance.Get(aiConfig.Name);

                if (aaiHandler == null)
                {
                    Log.Error($"not found aihandler: {aiConfig.Name}");
                    continue;
                }

                int ret = aaiHandler.Check(this, aiConfig);
                if (ret != 0)
                {
                    continue;
                }

                if (this.Current == aiConfig.Id)
                {
                    break;
                }

                this.Cancel(); // 取消之前的行为
                ETCancellationToken cancellationToken = new();
                this.CancellationToken = cancellationToken;
                this.Current = aiConfig.Id;

                aaiHandler.Execute(this, aiConfig).WithContext(cancellationToken);
                return;
            }

        }

        private void Cancel()
        {
            this.CancellationToken?.Cancel();
            this.Current = 0;
            this.CancellationToken = null;
        }

        public class AIComponent_int_AwakeSystem: AwakeSystem<AIComponent, int>
        {
            protected override void Awake(AIComponent self, int aiConfigId)
            {
                self.Awake(aiConfigId);
            }
        }

        public class AIComponent_DestroySystem: DestroySystem<AIComponent>
        {
            protected override void Destroy(AIComponent self)
            {
                self.Destroy();
            }
        }

    }
}