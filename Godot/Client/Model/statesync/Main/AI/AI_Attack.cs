using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lemon.Client
{
    public class AI_Attack: AAIHandler
    {
        public override int Check(AINode aiNode, AIConfig aiConfig)
        {
            long sec = TimeInfo.Instance.ClientNow() / 1000 % 15;
            if (sec >= 10)
            {
                return 0;
            }
            return 1;
        }

        public override async UniTask Execute(AINode aiNode, AIConfig aiConfig, CancellationToken cancellationToken)
        {
            Fiber fiber = aiNode.Fiber();

            Unit myUnit = UnitHelper.GetMyUnitFromClientScene(fiber.Root);
            if (myUnit == null)
            {
                return;
            }

            // 停在当前位置
            fiber.Root.GetNode<ClientSenderNode>().Send(C2M_Stop.Create());
            
            Log.Debug("开始攻击");

            for (int i = 0; i < 100000; ++i)
            {
                Log.Debug($"攻击: {i}次");

                // 因为协程可能被中断，任何协程都要传入cancellationToken，判断如果是中断则要返回
                await fiber.Root.GetNode<TimerNode>().WaitAsync(1000, cancellationToken);
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
            }
        }
    }
}