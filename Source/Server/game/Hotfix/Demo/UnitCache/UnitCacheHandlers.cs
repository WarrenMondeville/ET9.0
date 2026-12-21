using System.Collections.Generic;

namespace ET.Server
{
    [FriendOf(typeof(UnitCache))]
    [FriendOf(typeof(UnitCacheComponent))]
    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_AddOrUpdateUnitHandler: MessageHandler<Scene, Other2UnitCache_AddOrUpdateUnit, UnitCache2Other_AddOrUpdateUnit>
    {
        protected override async ETTask Run(Scene scene, Other2UnitCache_AddOrUpdateUnit request, UnitCache2Other_AddOrUpdateUnit response)
        {
            UnitCacheComponent component = scene.GetComponent<UnitCacheComponent>();
            string key = request.UnitId.ToString();
            if (!component.UnitCaches.TryGetValue(key, out UnitCache unitCache))
            {
                unitCache = component.AddChild<UnitCache>();
                unitCache.key = key;
                component.UnitCaches.Add(key, unitCache);
            }

            for (int i = 0; i < request.EntityTypes.Count && i < request.EntityBytes.Count; ++i)
            {
                unitCache.TypeBytes[request.EntityTypes[i]] = request.EntityBytes[i];
            }
            await ETTask.CompletedTask;
        }
    }

    [FriendOf(typeof(UnitCache))]
    [FriendOf(typeof(UnitCacheComponent))]
    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_GetUnitHandler: MessageHandler<Scene, Other2UnitCache_GetUnit, UnitCache2Other_GetUnit>
    {
        protected override async ETTask Run(Scene scene, Other2UnitCache_GetUnit request, UnitCache2Other_GetUnit response)
        {
            UnitCacheComponent component = scene.GetComponent<UnitCacheComponent>();
            if (!component.UnitCaches.TryGetValue(request.UnitId.ToString(), out UnitCache unitCache))
            {
                await ETTask.CompletedTask;
                return;
            }

            if (request.ComponnetNameList.Count == 0)
            {
                foreach ((string typeName, byte[] bytes) in unitCache.TypeBytes)
                {
                    response.ComponentNameList.Add(typeName);
                    response.EntityList.Add(bytes);
                }
            }
            else
            {
                foreach (string componentName in request.ComponnetNameList)
                {
                    foreach ((string typeName, byte[] bytes) in unitCache.TypeBytes)
                    {
                        if (typeName.EndsWith(componentName))
                        {
                            response.ComponentNameList.Add(typeName);
                            response.EntityList.Add(bytes);
                            break;
                        }
                    }
                }
            }
            await ETTask.CompletedTask;
        }
    }

    [FriendOf(typeof(UnitCache))]
    [FriendOf(typeof(UnitCacheComponent))]
    [MessageHandler(SceneType.UnitCache)]
    public class Other2UnitCache_DeleteUnitHandler: MessageHandler<Scene, Other2UnitCache_DeleteUnit, UnitCache2Other_DeleteUnit>
    {
        protected override async ETTask Run(Scene scene, Other2UnitCache_DeleteUnit request, UnitCache2Other_DeleteUnit response)
        {
            UnitCacheComponent component = scene.GetComponent<UnitCacheComponent>();
            string key = request.UnitId.ToString();
            if (component.UnitCaches.Remove(key, out UnitCache unitCache))
            {
                unitCache.Dispose();
            }
            await ETTask.CompletedTask;
        }
    }
}
