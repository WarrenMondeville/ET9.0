using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using YooAsset;

namespace ET.Client
{
    public static class IconHelper
    {
        private static string GetAtlasLocation(string atlasName)
        {
            // 图集文件名的实际大小写和目录名不一定一致（Icons/Icons.spriteatlas、Common/common.spriteatlas，
            // 文件名必须与图集内部 m_Name 一致否则 Unity 报警），所以按"原样 → 全小写"两种写法探测。
            // 不能只写全小写：打包后 YooAsset 的 location 表是大小写敏感的（Dictionary 默认序数比较），
            // 编辑器下 Windows 文件系统不敏感所以看不出问题，真机上会取不到图集。
            string exact = $"Assets/Res/Atlas/{atlasName}/{atlasName}.spriteatlas";
            if (YooAssets.CheckLocationValid(exact))
            {
                return exact;
            }
            string lower = atlasName.ToLower();
            return $"Assets/Res/Atlas/{atlasName}/{lower}.spriteatlas";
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
