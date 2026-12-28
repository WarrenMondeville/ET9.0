using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lemon
{
    public class AIHandlerAttribute: BaseAttribute
    {
    }
    
    [AIHandler]
    public abstract class AAIHandler: HandlerObject
    {
        // 检查是否满足条件
        public abstract int Check(AINode aiNode, AIConfig aiConfig);

        // 协程编写必须可以取消
        public abstract UniTask Execute(AINode aiNode, AIConfig aiConfig, CancellationToken cancellationToken);
    }
}