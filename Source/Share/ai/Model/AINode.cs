using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lemon
{
    // 客户端挂在ClientScene上，服务端挂在Unit上
    public partial class AINode: Entity, IAwake<int>, IDestroy
    {
        public int AIConfigId;
        
        private CancellationTokenSource cancellationTokenSource;

        public long Timer;

        public int Current;

                [Invoke(TimerInvokeType.AITimer)]
                public class AITimer: ATimer<AINode>
                {
                    protected override void Run(AINode self)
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

        public void Awake(int aiConfigId)
        {
            this.AIConfigId = aiConfigId;
            this.Timer = this.Root().GetNode<TimerNode>().NewRepeatedTimer(1000, TimerInvokeType.AITimer, this);
        }

        public void Destroy()
        {
            this.Root().GetNode<TimerNode>()?.Remove(ref this.Timer);
            this.Cancel();
        }

        private void Check()
        {
            Fiber fiber = this.Fiber();
            if (this.Parent == null)
            {
                fiber.Root.GetNode<TimerNode>().Remove(ref this.Timer);
                return;
            }

            var oneAI = AIConfigCategory.Instance.AIConfigs[this.AIConfigId];

            foreach (AIConfig aiConfig in oneAI)
            {

                AAIHandler aaiHandler = AIDispatcherNode.Instance.Get(aiConfig.Name);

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
                CancellationTokenSource cts = new();
                this.cancellationTokenSource = cts;
                this.Current = aiConfig.Id;

                aaiHandler.Execute(this, aiConfig, cts.Token).Forget();
                return;
            }

        }

        private void Cancel()
        {
            this.cancellationTokenSource?.Cancel();
            this.cancellationTokenSource?.Dispose();
            this.cancellationTokenSource = null;
            this.Current = 0;
        }



    }
}