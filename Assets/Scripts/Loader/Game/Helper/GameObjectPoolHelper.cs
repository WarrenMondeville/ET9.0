using System;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

namespace ET
{
    public static class GameObjectPoolHelper
    {
        private static Dictionary<string, GameObjectPool> poolDict = new Dictionary<string, GameObjectPool>();
        private static Dictionary<string, AssetHandle> assetHandles = new Dictionary<string, AssetHandle>();
        
        public static bool HasPool(string poolName)
        {
            return poolDict.ContainsKey(poolName);
        }

        /// <summary>
        /// 异步加载预制体并初始化对象池（禁止同步加载资源）
        /// </summary>
        public static async ETTask InitPoolAsync(string poolName, int size, PoolInflationType type = PoolInflationType.DOUBLE)
        {
            if (poolDict.ContainsKey(poolName))
            {
                return;
            }
            try
            {
                string location = ResolveUIAssetLocation(poolName);
                if (location == null)
                {
                    Debug.LogError("[ResourceManager] Invalid prefab name for pooling :" + poolName);
                    return;
                }

                if (!assetHandles.TryGetValue(location, out AssetHandle handle) || handle == null)
                {
                    handle = YooAssets.LoadAssetAsync<GameObject>(location);
                    assetHandles[location] = handle;
                }
                await handle.Task;
                if (poolDict.ContainsKey(poolName))
                {
                    return;
                }

                GameObject pb = handle.AssetObject as GameObject;
                if (pb == null)
                {
                    Debug.LogError("[ResourceManager] Failed to load prefab for pooling :" + location);
                    return;
                }

                GameObject poolRoot = GameObject.Find("Global/PoolRoot");
                if (poolRoot == null)
                {
                    poolRoot = GameObject.Find("Global");
                }
                if (poolRoot == null)
                {
                    Debug.LogError("[ResourceManager] PoolRoot not found for pooling :" + poolName);
                    return;
                }
                poolDict[poolName] = new GameObjectPool(poolName, pb, poolRoot, size, type);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        
        public static async ETTask InitPoolFormGamObjectAsync(  GameObject pb, int size, PoolInflationType type = PoolInflationType.DOUBLE)
        {
            string poolName = pb.name;
            if (poolDict.ContainsKey(poolName))
            {
                return;
            }
            else
            {
                try
                {
                    if (pb == null)
                    {
                        Debug.LogError("[ResourceManager] Invalide prefab name for pooling :" + poolName);
                        return;
                    }
                    GameObject poolRoot = GameObject.Find("Global/PoolRoot");
                    if (poolRoot == null)
                    {
                        poolRoot = GameObject.Find("Global");
                    }
                    poolDict[poolName] = new GameObjectPool(poolName, pb, poolRoot, size, type);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }

            await ETTask.CompletedTask;
        }
        
        
        /// <summary>
        /// Returns an available object from the pool 
        /// OR null in case the pool does not have any object available & can grow size is false.
        /// </summary>
        /// <OtherParam name="poolName"></OtherParam>
        /// <returns></returns>
        public static GameObject GetObjectFromPool( string poolName,    bool autoActive = true)
        {
            GameObject result = null;

            if (!poolDict.ContainsKey(poolName))
            {
                Debug.LogWarning("[ResourceManager] Pool is not ready, call InitPoolAsync first :" + poolName);
                return null;
            }

            if (poolDict.ContainsKey(poolName))
            {
                GameObjectPool pool = poolDict[poolName];
                result = pool.NextAvailableObject(autoActive);
                //scenario when no available object is found in pool
#if UNITY_EDITOR
                if (result == null)
                {
                    Debug.LogWarning("[ResourceManager]:No object available in " + poolName);
                }
#endif
            }
#if UNITY_EDITOR
            else
            {
                Debug.LogError("[ResourceManager]:Invalid pool name specified: " + poolName);
            }
#endif
            return result;
        }

        
        /// <summary>
        /// Return obj to the pool
        /// </summary>
        /// <OtherParam name="go"></OtherParam>
        public static void ReturnObjectToPool( GameObject go)
        {
            PoolObject po = go.GetComponent<PoolObject>();
            if (po == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("Specified object is not a pooled instance: " + go.name);
#endif
            }
            else
            {
                GameObjectPool pool = null;
                if (poolDict.TryGetValue(po.poolName, out pool))
                {
                    pool.ReturnObjectToPool(po);
                }
#if UNITY_EDITOR
                else
                {
                    Debug.LogWarning("No pool available with name: " + po.poolName);
                }
#endif
            }
        }

        /// <summary>
        /// Return obj to the pool
        /// </summary>
        /// <OtherParam name="t"></OtherParam>
        public static void ReturnTransformToPool( Transform t)
        {
            if (t == null)
            {
#if UNITY_EDITOR
                Debug.LogError("[ResourceManager] try to return a null transform to pool!");
#endif
                return;
            }
            ReturnObjectToPool(t.gameObject);
        }

        public static string ResolveUIAssetLocation(string assetName)
        {
            if (string.IsNullOrEmpty(assetName))
            {
                return null;
            }

            if (assetName.StartsWith("Assets/"))
            {
                return assetName;
            }

            string[] itemDirs = { "Item", "Common", "Dlg" };
            foreach (string dir in itemDirs)
            {
                string location = $"Assets/Res/game/Bundles/UI/{dir}/{assetName}.prefab";
                if (YooAssets.CheckLocationValid(location))
                {
                    return location;
                }
            }

            return $"Assets/Res/game/Bundles/UI/Item/{assetName}.prefab";
        }
    }
}
