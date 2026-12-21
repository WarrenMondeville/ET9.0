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

        private static SpriteAtlas GetAtlas(string atlasName)
        {
            string location = GetAtlasLocation(atlasName);
            Dictionary<string, HandleBase> atlasHandles = GlobalComponent.Instance.AssetHandles;
            if (!atlasHandles.TryGetValue(location, out HandleBase handle))
            {
                handle = YooAssets.LoadAssetSync<SpriteAtlas>(location);
                atlasHandles[location] = handle;
            }
            return (handle as AssetHandle)?.AssetObject as SpriteAtlas;
        }

        /// <summary>
        /// 同步加载图集图片资源
        /// </summary>
        public static Sprite LoadIconSprite(string atlasName, string spriteName)
        {
            try
            {
                SpriteAtlas spriteAtlas = GetAtlas(atlasName);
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

        /// <summary>
        /// 异步加载图集图片资源
        /// </summary>
        public static async ETTask<Sprite> LoadIconSpriteAsync(string atlasName, string spriteName)
        {
            try
            {
                string location = GetAtlasLocation(atlasName);
                Dictionary<string, HandleBase> atlasHandles = GlobalComponent.Instance.AssetHandles;
                if (!atlasHandles.TryGetValue(location, out HandleBase handle))
                {
                    handle = YooAssets.LoadAssetAsync<SpriteAtlas>(location);
                    await handle.Task;
                    atlasHandles[location] = handle;
                }
                SpriteAtlas spriteAtlas = (handle as AssetHandle)?.AssetObject as SpriteAtlas;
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
