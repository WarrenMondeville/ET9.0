using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.LoginCenter)]
    public class G2L_AddLoginRecordHandler: MessageHandler<Scene, G2L_AddLoginRecord, L2G_AddLoginRecord>
    {
        protected override async UniTask Run(Scene scene, G2L_AddLoginRecord request, L2G_AddLoginRecord response)
        {
            long accountId = request.AccountId;
            using (await scene.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginCenterLock, accountId.GetHashCode()))
            {
                scene.GetNode<LoginInfoRecordNode>().Remove(accountId);
                scene.GetNode<LoginInfoRecordNode>().Add(accountId, request.ServerId);
            }
            await UniTask.CompletedTask;
        }
    }
}
