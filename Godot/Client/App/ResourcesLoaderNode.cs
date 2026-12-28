using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    /// <summary>
    /// Godot 版资源加载器：跟随实体生命周期，异步加载 Godot 资源并缓存实例化对象/节点。
    /// </summary>
    public partial class ResourcesLoaderNode: Entity, IAwake, IAwake<string>, IDestroy
    {
        private readonly Dictionary<string, Resource> assets = new Dictionary<string, Resource>();
        private readonly List<Node> ownedNodes = new List<Node>();

        public void Awake()
        {
        }

        public void Awake(string _)
        {
        }

        public void Destroy()
        {
            foreach (Node node in this.ownedNodes)
            {
                if (node != null && GodotObject.IsInstanceValid(node))
                {
                    node.QueueFree();
                }
            }
            this.ownedNodes.Clear();
            this.assets.Clear();
        }

        public async UniTask<T> LoadAssetAsync<T>(string resPath) where T : Resource
        {
            try
            {
                if (this.assets.TryGetValue(resPath, out Resource cached) && cached is T cachedTyped)
                {
                    await UniTask.CompletedTask;
                    return cachedTyped;
                }

                Resource resource = await GodotAssetService.LoadResourceAsync(resPath);
                if (resource == null)
                {
                    Log.Error($"godot resource load failed: {resPath}");
                    return null;
                }

                this.assets[resPath] = resource;
                return resource as T;
            }
            catch (Exception e)
            {
                Log.Error($"godot resource load failed: {resPath}\n{e}");
                return null;
            }
        }

        public async UniTask<PackedScene> LoadPackedSceneAsync(string resPath)
        {
            return await this.LoadAssetAsync<PackedScene>(resPath);
        }

        public T Instantiate<T>(PackedScene scene, Node parent) where T : Node
        {
            if (scene == null)
            {
                return null;
            }
            T node = scene.Instantiate<T>();
            if (parent != null)
            {
                parent.AddChild(node);
            }
            this.ownedNodes.Add(node);
            return node;
        }

        public void TrackNode(Node node)
        {
            if (node != null)
            {
                this.ownedNodes.Add(node);
            }
        }
    }
}
