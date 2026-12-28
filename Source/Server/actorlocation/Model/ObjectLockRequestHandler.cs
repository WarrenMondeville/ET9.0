using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Location)]
    public class ObjectLockRequestHandler: MessageHandler<Scene, ObjectLockRequest, ObjectLockResponse>
    {
        protected override async UniTask Run(Scene scene, ObjectLockRequest request, ObjectLockResponse response)
        {
            await scene.GetNode<LocationManagerComoponent>().Get(request.Type).Lock(request.Key, request.ActorId, request.Time);
        }
    }
}