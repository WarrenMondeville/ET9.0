using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.LoginCenter)]
    public class G2L_RemoveLoginRecordHandler: MessageHandler<Scene, G2L_RemoveLoginRecord, L2G_RemoveLoginRecord>
    {
        protected override async UniTask Run(Scene scene, G2L_RemoveLoginRecord request, L2G_RemoveLoginRecord response)
        {
            long accountId = request.AccountId;
            using (await scene.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.LoginCenterLock, accountId.GetHashCode()))
            {
                int zone = scene.GetNode<LoginInfoRecordNode>().Get(accountId);
                if (request.ServerId == zone)
                {
                    scene.GetNode<LoginInfoRecordNode>().Remove(accountId);
                }
            }
            await UniTask.CompletedTask;
        }
    }
}
