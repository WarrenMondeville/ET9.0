using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using YooAsset;

namespace ET.Client
{
    [FriendOf(typeof(GlobalComponent))]
    public static class IconHelper
    {
        private static string GetAtlasLocation(string atlasName)
        {
            string lower = atlasName.ToLower();
            return $"Assets/Res/game/Bundles/Atlas/{atlasName}/{lower}.spriteatlas";
        }

        private static async ETTask<SpriteAtlas> GetAtlasAsync(string atlasName)
        {
            string location = GetAtlasLocation(atlasName);
            Dictionary<string, HandleBase> atlasHandles = GlobalComponent.Instance.AssetHandles;
            if (!atlasHandles.TryGetValue(location, out HandleBase handle) || handle == null)
            {
                handle = YooAssets.LoadAssetAsync<SpriteAtlas>(location);
                atlasHandles[location] = handle;
            }
            AssetHandle assetHandle = handle as AssetHandle;
            if (assetHandle == null)
            {
                return null;
            }
            await assetHandle.Task;
            return assetHandle.AssetObject as SpriteAtlas;
        }

        /// <summary>
        /// 异步加载图集图片资源（禁止同步加载资源）
        /// </summary>
        public static async ETTask<Sprite> LoadIconSpriteAsync(string atlasName, string spriteName)
        {
            try
            {
                SpriteAtlas spriteAtlas = await GetAtlasAsync(atlasName);
                if (spriteAtlas == null)
                {
                    Log.Error($"spriteAtlas is null: {atlasName}");
                    return null;
                }
                Sprite sprite = spriteAtlas.GetSprite(spriteName);
                if (null == sprite)
                {
                    Log.Warning($"sprite is null: {spriteName}");
                }
                return sprite;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return null;
            }
        }
    }
}
