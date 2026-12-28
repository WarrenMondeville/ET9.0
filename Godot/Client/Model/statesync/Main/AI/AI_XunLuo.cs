using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Client
{
    public class AI_XunLuo: AAIHandler
    {
        public override int Check(AINode aiNode, AIConfig aiConfig)
        {
            long sec = TimeInfo.Instance.ClientNow() / 1000 % 15;
            if (sec < 10)
            {
                return 0;
            }
            return 1;
        }

        public override async UniTask Execute(AINode aiNode, AIConfig aiConfig, CancellationToken cancellationToken)
        {
            Scene root = aiNode.Root();

            Unit myUnit = UnitHelper.GetMyUnitFromClientScene(root);
            if (myUnit == null)
            {
                return;
            }
            
            Log.Debug("开始巡逻");

            while (true)
            {
                XunLuoPathNode xunLuoPathNode = myUnit.GetNode<XunLuoPathNode>();
                float3 nextTarget = xunLuoPathNode.GetCurrent();
                await myUnit.MoveToAsync(nextTarget, cancellationToken);
                
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                xunLuoPathNode.MoveNext();
            }
        }
    }
}