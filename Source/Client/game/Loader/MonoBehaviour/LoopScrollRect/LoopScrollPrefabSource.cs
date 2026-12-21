using System;
using UnityEngine;
using System.Collections;
using ET;


namespace UnityEngine.UI
{
    [System.Serializable]
    public class LoopScrollPrefabSource 
    {
        public string prefabName;
        public int poolSize = 5;

        private bool inited = false;
        private bool loading = false;
        private bool inGetObject = false;
        [NonSerialized] public Action onPoolReady;
        public virtual GameObject GetObject(int index)
        {
            try
            {
                if(!inited)
                {
                    if (!GameObjectPoolHelper.HasPool(prefabName) && !loading)
                    {
                        loading = true;
                        inGetObject = true;
                        try
                        {
                            InitPoolAsync().NoContext();
                        }
                        finally
                        {
                            inGetObject = false;
                        }
                    }
                    if (!inited)
                    {
                        return null;
                    }
                }
                if (!GameObjectPoolHelper.HasPool(prefabName))
                {
                    return null;
                }
                return GameObjectPoolHelper.GetObjectFromPool(prefabName);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return null;
            }
        }

        private async ETTask InitPoolAsync()
        {
            try
            {
                await GameObjectPoolHelper.InitPoolAsync(prefabName, poolSize);
                inited = true;
                // 预制体已缓存时 await 可能同步完成：由 GetObject 直接返回对象，避免回调重入 RefillCells
                if (!inGetObject)
                {
                    onPoolReady?.Invoke();
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
            finally
            {
                loading = false;
            }
        }
        
        public virtual void ReturnObject(Transform go , bool isDestroy = false)
        {
            try
            {
                if (isDestroy)
                {
                    UnityEngine.GameObject.Destroy(go.gameObject);
                }
                else
                {
                    GameObjectPoolHelper.ReturnObjectToPool(go.gameObject);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}
