using System.Collections.Generic;
using UnityEngine.SceneManagement;
using YooAsset;

namespace ET.Client
{
    /// <summary>
    /// 用来管理资源，生命周期跟随Parent，比如CurrentScene用到的资源应该用CurrentScene的ResourcesLoaderComponent来加载
    /// 这样CurrentScene释放后，它用到的所有资源都释放了
    /// </summary>
    [EnableMethod]
    [ComponentOf]
    public partial class ResourcesLoaderComponent : Entity, IAwake, IAwake<string>, IDestroy
    {
        public ResourcePackage package;
        public Dictionary<string, HandleBase> handlers = new();

        private void Awake()
        {
            this.package = YooAssets.GetPackage("DefaultPackage");
        }

        private void Awake(string packageName)
        {
            this.package = YooAssets.GetPackage(packageName);
        }

        private void Destroy()
        {
            foreach (var kv in this.handlers)
            {
                switch (kv.Value)
                {
                    case AssetHandle handle:
                        handle.Release();
                        break;
                    case AllAssetsHandle handle:
                        handle.Release();
                        break;
                    case SubAssetsHandle handle:
                        handle.Release();
                        break;
                    case RawFileHandle handle:
                        handle.Release();
                        break;
                    case SceneHandle handle:
                        handle.UnloadAsync();
                        break;
                }
            }
        }

        public async ETTask<T> LoadAssetAsync<T>(string location) where T : UnityEngine.Object
        {
            using CoroutineLock coroutineLock = await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.ResourcesLoader, location.GetHashCode());

            HandleBase handler;
            if (!this.handlers.TryGetValue(location, out handler))
            {
                handler = this.package.LoadAssetAsync<T>(location);

                await handler.Task;

                this.handlers.Add(location, handler);
            }

            return (T)((AssetHandle)handler).AssetObject;
        }

        public async ETTask<Dictionary<string, T>> LoadAllAssetsAsync<T>(string location) where T : UnityEngine.Object
        {
            using CoroutineLock coroutineLock = await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.ResourcesLoader, location.GetHashCode());

            HandleBase handler;
            if (!this.handlers.TryGetValue(location, out handler))
            {
                handler = this.package.LoadAllAssetsAsync<T>(location);
                await handler.Task;
                this.handlers.Add(location, handler);
            }

            Dictionary<string, T> dictionary = new Dictionary<string, T>();
            foreach (UnityEngine.Object assetObj in ((AllAssetsHandle)handler).AllAssetObjects)
            {
                T t = assetObj as T;
                dictionary.Add(t.name, t);
            }

            return dictionary;
        }

        public async ETTask LoadSceneAsync(string location, LoadSceneMode loadSceneMode)
        {
            using CoroutineLock coroutineLock = await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.ResourcesLoader, location.GetHashCode());

            HandleBase handler;
            if (this.handlers.TryGetValue(location, out handler))
            {
                return;
            }

            handler = this.package.LoadSceneAsync(location);

            await handler.Task;
            this.handlers.Add(location, handler);
        }

        public class ResourcesLoaderComponent_AwakeSystem: AwakeSystem<ResourcesLoaderComponent>
        {
            protected override void Awake(ResourcesLoaderComponent self)
            {
                self.Awake();
            }
        }

        public class ResourcesLoaderComponent_string_AwakeSystem: AwakeSystem<ResourcesLoaderComponent, string>
        {
            protected override void Awake(ResourcesLoaderComponent self, string packageName)
            {
                self.Awake(packageName);
            }
        }

        public class ResourcesLoaderComponent_DestroySystem: DestroySystem<ResourcesLoaderComponent>
        {
            protected override void Destroy(ResourcesLoaderComponent self)
            {
                self.Destroy();
            }
        }
    }
}