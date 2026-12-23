using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using YooAsset;

namespace ET
{
    /// <summary>
    /// 远端资源地址查询服务类
    /// </summary>
    public class RemoteServices : IRemoteServices
    {
        private readonly string _defaultHostServer;
        private readonly string _fallbackHostServer;

        public RemoteServices(string defaultHostServer, string fallbackHostServer)
        {
            _defaultHostServer = defaultHostServer;
            _fallbackHostServer = fallbackHostServer;
        }

        string IRemoteServices.GetRemoteMainURL(string fileName)
        {
            return $"{_defaultHostServer}/{fileName}";
        }

        string IRemoteServices.GetRemoteFallbackURL(string fileName)
        {
            return $"{_fallbackHostServer}/{fileName}";
        }
    }

    public class ResourcesComponent : Singleton<ResourcesComponent>, ISingletonAwake
    {
        public void Awake()
        {
            YooAssets.Initialize();
        }

        protected override void Destroy()
        {
            // YooAsset's own YooAssetsDriver (DontDestroyOnLoad) calls YooAssets.OnApplicationQuit() in Editor;
            // that API is internal to the YooAsset package assembly, so nothing to do here.
        }

        public async ETTask CreatePackageAsync(string packageName, bool isDefault = false)
        {
            YooConfig yooConfig = Resources.Load<YooConfig>("YooConfig");
            ResourcePackage package = YooAssets.CreatePackage(packageName);
            if (isDefault)
            {
                YooAssets.SetDefaultPackage(package);
            }

            // 编辑器下的模拟模式
            switch (yooConfig.EPlayMode)
            {
                case EPlayMode.EditorSimulateMode:
                    {
                        PackageInvokeBuildResult buildResult = EditorSimulateModeHelper.SimulateBuild(packageName);
                        string packageRoot = buildResult.PackageRootDirectory;
                        FileSystemParameters editorFileSystemParams = FileSystemParameters.CreateDefaultEditorFileSystemParameters(packageRoot);
                        EditorSimulateModeParameters initParameters = new();
                        initParameters.EditorFileSystemParameters = editorFileSystemParams;
                        await package.InitializeAsync(initParameters).Task;
                        break;
                    }
                case EPlayMode.OfflinePlayMode:
                    {
                        FileSystemParameters buildinFileSystemParams = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
                        OfflinePlayModeParameters initParameters = new();
                        initParameters.BuildinFileSystemParameters = buildinFileSystemParams;
                        await package.InitializeAsync(initParameters).Task;
                        break;
                    }
                case EPlayMode.HostPlayMode:
                    {
                        string primaryUrl = string.IsNullOrWhiteSpace(yooConfig.Url1) ? yooConfig.Url2 : yooConfig.Url1;
                        string fallbackUrl = string.IsNullOrWhiteSpace(yooConfig.Url2) ? primaryUrl : yooConfig.Url2;
                        string appVersion = await GetVerion(primaryUrl, fallbackUrl, package.PackageName);
                        string defaultHostServer = GetHostServerURL(primaryUrl, package.PackageName, appVersion);
                        string fallbackHostServer = GetHostServerURL(fallbackUrl, package.PackageName, appVersion);
                        IRemoteServices remoteServices = new RemoteServices(defaultHostServer, fallbackHostServer);
                        FileSystemParameters cacheFileSystemParams = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices);
                        FileSystemParameters buildinFileSystemParams = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
                        HostPlayModeParameters initParameters = new();
                        initParameters.BuildinFileSystemParameters = buildinFileSystemParams;
                        initParameters.CacheFileSystemParameters = cacheFileSystemParams;
                        await package.InitializeAsync(initParameters).Task;
                        break;
                    }
                case EPlayMode.WebPlayMode:
                    {
                        string primaryUrl = string.IsNullOrWhiteSpace(yooConfig.Url1) ? yooConfig.Url2 : yooConfig.Url1;
                        string fallbackUrl = string.IsNullOrWhiteSpace(yooConfig.Url2) ? primaryUrl : yooConfig.Url2;
                        string appVersion = await GetVerion(primaryUrl, fallbackUrl, package.PackageName);
                        string defaultHostServer = GetHostServerURL(primaryUrl, package.PackageName, appVersion);
                        string fallbackHostServer = GetHostServerURL(fallbackUrl, package.PackageName, appVersion);
                        IRemoteServices remoteServices = new RemoteServices(defaultHostServer, fallbackHostServer);
                        FileSystemParameters webServerFileSystemParams = FileSystemParameters.CreateDefaultWebServerFileSystemParameters();
                        FileSystemParameters webRemoteFileSystemParams = FileSystemParameters.CreateDefaultWebRemoteFileSystemParameters(remoteServices); //支持跨域下载

                        WebPlayModeParameters initParameters = new();
                        initParameters.WebServerFileSystemParameters = webServerFileSystemParams;
                        initParameters.WebRemoteFileSystemParameters = webRemoteFileSystemParams;

                        await package.InitializeAsync(initParameters).Task;
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException();
            }

            RequestPackageVersionOperation op = package.RequestPackageVersionAsync();
            await op.Task;
            await package.UpdatePackageManifestAsync(op.PackageVersion).Task;
        }

        public async ETTask<string> GetVerion(string url1, string url2, string packageName)
        {
            List<string> urls = new List<string>();
            if (!string.IsNullOrWhiteSpace(url1))
            {
                string versionUrl = $"{GetPackageRootURL(url1.Trim(), packageName)}/version.txt";
                urls.Add(versionUrl);
            }

            if (!string.IsNullOrWhiteSpace(url2))
            {
                string versionUrl = $"{GetPackageRootURL(url2.Trim(), packageName)}/version.txt";
                urls.Add(versionUrl);
            }

            urls.Add($"{Application.streamingAssetsPath}/version.txt" );

            List<string> errors = new List<string>();
            foreach (string url in urls)
            {
                try
                {
                    using UnityWebRequest request = UnityWebRequest.Get(url);
                    request.timeout = 10;
                    await request.SendWebRequest();
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        throw new Exception($"responseCode: {request.responseCode}, error: {request.error}");
                    }

                    string version = request.downloadHandler.text?.Trim().Trim('\uFEFF');
                    if (!IsValidVersion(version))
                    {
                        throw new Exception($"invalid version content: [{version}]");
                    }

                    Log.Info($"GetVerion success: url={url}, version={version}");
                    return version;
                }
                catch (Exception e)
                {
                    string error = $"url={url}, error={e.Message}";
                    errors.Add(error);
                    Log.Warning($"GetVerion fail: {error}");
                }
            }

            throw new Exception($"GetVerion fail, url1={url1}, url2={url2}, packageName={packageName}, details: [{string.Join("; ", errors)}]");
        }

        private static bool IsValidVersion(string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                return false;
            }

            foreach (char c in version)
            {
                if (char.IsWhiteSpace(c) || c == '/' || c == '\\' || c == '?' || c == '#')
                {
                    return false;
                }
            }

            return true;
        }

        string GetPackageRootURL(string url, string packageName)
        {
            string hostServerIP = (url ?? string.Empty).TrimEnd('/');
            string platformFolder = GetPlatformFolder();
            if (platformFolder == "WebGL")
            {
                return $"{hostServerIP}/StreamingAssets/Bundles/{packageName}";
            }

            return $"{hostServerIP}/Bundles/{platformFolder}/{packageName}";
        }

        private static string GetPlatformFolder()
        {
#if UNITY_EDITOR
            switch (UnityEditor.EditorUserBuildSettings.activeBuildTarget)
            {
                case UnityEditor.BuildTarget.Android:
                    return "Android";
                case UnityEditor.BuildTarget.iOS:
                    return "iOS";
                case UnityEditor.BuildTarget.WebGL:
                    return "WebGL";
                case UnityEditor.BuildTarget.StandaloneOSX:
                    return "StandaloneOSX";
                case UnityEditor.BuildTarget.StandaloneLinux64:
                    return "StandaloneLinux64";
                default:
                    return "StandaloneWindows64";
            }
#else
            switch (Application.platform)
            {
                case RuntimePlatform.Android:
                    return "Android";
                case RuntimePlatform.IPhonePlayer:
                    return "iOS";
                case RuntimePlatform.WebGLPlayer:
                    return "WebGL";
                case RuntimePlatform.OSXPlayer:
                    return "StandaloneOSX";
                case RuntimePlatform.LinuxPlayer:
                    return "StandaloneLinux64";
                default:
                    return "StandaloneWindows64";
            }
#endif
        }

        string GetHostServerURL(string url, string packageName, string appVersion)
        {
            string packageRoot = GetPackageRootURL(url, packageName);
            if (GetPlatformFolder() == "WebGL")
            {
                return packageRoot;
            }

            return $"{packageRoot}/{appVersion}";
        }

        public void DestroyPackage(string packageName)
        {
            ResourcePackage package = YooAssets.GetPackage(packageName);
            package.DestroyAsync();
        }

        /// <summary>
        /// 主要用来加载dll config aotdll，因为这时候纤程还没创建，无法使用ResourcesLoaderComponent。
        /// 游戏中的资源应该使用ResourcesLoaderComponent来加载
        /// </summary>
        public async ETTask<T> LoadAssetAsync<T>(string location) where T : UnityEngine.Object
        {
            AssetHandle handle = YooAssets.LoadAssetAsync<T>(location);
            await handle.Task;
            T t = (T)handle.AssetObject;
            handle.Release();
            return t;
        }

        /// <summary>
        /// 主要用来加载dll config aotdll，因为这时候纤程还没创建，无法使用ResourcesLoaderComponent。
        /// 游戏中的资源应该使用ResourcesLoaderComponent来加载
        /// </summary>
        public async ETTask<Dictionary<string, T>> LoadAllAssetsAsync<T>(string location) where T : UnityEngine.Object
        {
            AllAssetsHandle allAssetsOperationHandle = YooAssets.LoadAllAssetsAsync<T>(location);
            await allAssetsOperationHandle.Task;
            Dictionary<string, T> dictionary = new Dictionary<string, T>();
            foreach (UnityEngine.Object assetObj in allAssetsOperationHandle.AllAssetObjects)
            {
                T t = assetObj as T;
                dictionary.Add(t.name, t);
            }

            allAssetsOperationHandle.Release();
            return dictionary;
        }
    }
}
