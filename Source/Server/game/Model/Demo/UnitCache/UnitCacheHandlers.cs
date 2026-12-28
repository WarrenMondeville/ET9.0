using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_AddOrUpdateUnitHandler: MessageHandler<Scene, Other2UnitCache_AddOrUpdateUnit, UnitCache2Other_AddOrUpdateUnit>
    {
        protected override async UniTask Run(Scene scene, Other2UnitCache_AddOrUpdateUnit request, UnitCache2Other_AddOrUpdateUnit response)
        {
            UnitCacheNode node = scene.GetNode<UnitCacheNode>();
            string key = request.UnitId.ToString();
            if (!node.UnitCaches.TryGetValue(key, out UnitCache unitCache))
            {
                unitCache = node.AddChild<UnitCache>();
                unitCache.key = key;
                node.UnitCaches.Add(key, unitCache);
            }

            for (int i = 0; i < request.EntityTypes.Count && i < request.EntityBytes.Count; ++i)
            {
                unitCache.TypeBytes[request.EntityTypes[i]] = request.EntityBytes[i];
            }
            await UniTask.CompletedTask;
        }
    }

    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_GetUnitHandler: MessageHandler<Scene, Other2UnitCache_GetUnit, UnitCache2Other_GetUnit>
    {
        protected override async UniTask Run(Scene scene, Other2UnitCache_GetUnit request, UnitCache2Other_GetUnit response)
        {
            UnitCacheNode node = scene.GetNode<UnitCacheNode>();
            if (!node.UnitCaches.TryGetValue(request.UnitId.ToString(), out UnitCache unitCache))
            {
                await UniTask.CompletedTask;
                return;
            }

            if (request.NodeNameList.Count == 0)
            {
                foreach ((string typeName, byte[] bytes) in unitCache.TypeBytes)
                {
                    response.NodeNameList.Add(typeName);
                    response.EntityList.Add(bytes);
                }
            }
            else
            {
                foreach (string nodeName in request.NodeNameList)
                {
                    foreach ((string typeName, byte[] bytes) in unitCache.TypeBytes)
                    {
                        if (typeName.EndsWith(nodeName))
                        {
                            response.NodeNameList.Add(typeName);
                            response.EntityList.Add(bytes);
                            break;
                        }
                    }
                }
            }
            await UniTask.CompletedTask;
        }
    }

    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_DeleteUnitHandler: MessageHandler<Scene, Other2UnitCache_DeleteUnit, UnitCache2Other_DeleteUnit>
    {
        protected override async UniTask Run(Scene scene, Other2UnitCache_DeleteUnit request, UnitCache2Other_DeleteUnit response)
        {
            UnitCacheNode node = scene.GetNode<UnitCacheNode>();
            string key = request.UnitId.ToString();
            if (node.UnitCaches.Remove(key, out UnitCache unitCache))
            {
                unitCache.Dispose();
            }
            await UniTask.CompletedTask;
        }
    }
}
