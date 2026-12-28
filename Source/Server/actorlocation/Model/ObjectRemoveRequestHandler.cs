using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Location)]
    public class ObjectRemoveRequestHandler: MessageHandler<Scene, ObjectRemoveRequest, ObjectRemoveResponse>
    {
        protected override async UniTask Run(Scene scene, ObjectRemoveRequest request, ObjectRemoveResponse response)
        {
            await scene.GetNode<LocationManagerComoponent>().Get(request.Type).Remove(request.Key);
        }
    }
}