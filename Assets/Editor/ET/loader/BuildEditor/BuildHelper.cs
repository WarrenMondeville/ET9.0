using System;
using System.IO;
using System.Linq;
using HybridCLR.Commands;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using YooAsset;
using YooAsset.Editor;

namespace ET
{
    public static class BuildHelper
    {
        private const string relativeDirPrefix = "./Release";
        private const string yooConfigPath = "Assets/Res/yooassets/Resources/YooConfig.asset";
        private const string yooPackageName = "DefaultPackage";

        public static string BuildFolder = "./Release/{0}/StreamingAssets/";

        public static bool IsBuilding { get; private set; }

#if ENABLE_VIEW
        [MenuItem("ET/Loader/Remove ENABLE_VIEW", false, ETMenuItemPriority.ChangeDefine)]
        public static void RemoveEnableView()
        {
            DefineHelper.EnableDefineSymbols("ENABLE_VIEW", false);
        }
#else
        [MenuItem("ET/Loader/Add ENABLE_VIEW", false, ETMenuItemPriority.ChangeDefine)]
        public static void AddEnableView()
        {
            DefineHelper.EnableDefineSymbols("ENABLE_VIEW", true);
        }
#endif

        public static void Build(PlatformType type, BuildOptions buildOptions)
        {
            if (IsBuilding)
            {
                Log.Error("build is already running!");
                return;
            }

            BuildTarget buildTarget = BuildTarget.StandaloneWindows;
            string programName = "ET";
            string exeName = programName;
            switch (type)
            {
                case PlatformType.Windows:
                    buildTarget = BuildTarget.StandaloneWindows64;
                    exeName += ".exe";
                    break;
                case PlatformType.Android:
                    buildTarget = BuildTarget.Android;
                    exeName += ".apk";
                    break;
                case PlatformType.IOS:
                    buildTarget = BuildTarget.iOS;
                    break;
                case PlatformType.MacOS:
                    buildTarget = BuildTarget.StandaloneOSX;
                    break;
                case PlatformType.Linux:
                    buildTarget = BuildTarget.StandaloneLinux64;
                    break;
                case PlatformType.WebGL:
                    buildTarget = BuildTarget.WebGL;
                    break;
            }

            if (EditorUserBuildSettings.activeBuildTarget != buildTarget)
            {
                Log.Error($"current active build target is {EditorUserBuildSettings.activeBuildTarget}, please switch to {buildTarget} in Build Settings first");
                return;
            }

            IsBuilding = true;
            bool oldDevelopment = EditorUserBuildSettings.development;
            YooConfig yooConfig = null;
            EPlayMode oldPlayMode = EPlayMode.EditorSimulateMode;
            bool playModeChanged = false;
            try
            {
                AssetDatabase.Refresh();

                Debug.Log("start build");

                // HybridCLR CheckSettings 会校验 MethodBridge.inc 的 DEVELOPMENT 标记与 Build Settings 的 Development Build 一致
                bool development = (buildOptions & BuildOptions.Development) != 0;
                EditorUserBuildSettings.development = development;

                // 1. HybridCLR 代码生成：Il2CppDef / LinkXml / StrippedAotDlls / MethodBridge / AOTGenericReference
                PrebuildCommand.GenerateAll();

                // 2. 复制补充元数据所需的 AOT dll 到 YooAsset 收集目录
                HybridCLREditor.CopyAotDll();

                // 3. 打 YooAsset 资源包（SBP 管线），并把内置文件拷贝到 StreamingAssets
                if (!BuildYooAssetBundles(buildTarget, out string yooError))
                {
                    Log.Error($"YooAsset build failed: {yooError}");
                    return;
                }

                // 4. Player 不支持 EditorSimulateMode，打包期间临时切换到 OfflinePlayMode（内置包已拷贝到 StreamingAssets，可离线运行），打包完成后恢复
                yooConfig = AssetDatabase.LoadAssetAtPath<YooConfig>(yooConfigPath);
                if (yooConfig == null)
                {
                    Log.Error($"not found {yooConfigPath}");
                    return;
                }
                oldPlayMode = yooConfig.EPlayMode;
                if (oldPlayMode == EPlayMode.EditorSimulateMode)
                {
                    yooConfig.EPlayMode = EPlayMode.OfflinePlayMode;
                    EditorUtility.SetDirty(yooConfig);
                    AssetDatabase.SaveAssets();
                    playModeChanged = true;
                }
                Debug.Log($"build player, yoo PlayMode: {yooConfig.EPlayMode}, development: {development}");

                string[] levels = { "Assets/Res/loader/Scenes/Init.unity" };
                UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(levels, $"{relativeDirPrefix}/{exeName}", buildTarget, buildOptions);
                if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                {
                    Debug.Log($"BuildResult:{report.summary.result}");
                    return;
                }

                Debug.Log($"finish build, result: {report.summary.result}, totalTime: {report.summary.totalTime}, totalSize: {report.summary.totalSize}");
                EditorUtility.OpenWithDefaultApp(relativeDirPrefix);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                EditorUserBuildSettings.development = oldDevelopment;
                if (playModeChanged && yooConfig != null)
                {
                    yooConfig.EPlayMode = oldPlayMode;
                    EditorUtility.SetDirty(yooConfig);
                    AssetDatabase.SaveAssets();
                }
                IsBuilding = false;
            }
        }

        private static bool BuildYooAssetBundles(BuildTarget buildTarget, out string error)
        {
            error = null;
            EBuildPipeline buildPipeline = EBuildPipeline.ScriptableBuildPipeline;
            var setting = AssetBundleCollectorSettingData.Setting;
            string builtinShadersBundleName = DefaultPackRule.CreateShadersPackRuleResult().GetBundleName(yooPackageName, setting.UniqueBundleName);

            ScriptableBuildParameters buildParameters = new ScriptableBuildParameters();
            buildParameters.BuildOutputRoot = AssetBundleBuilderHelper.GetDefaultBuildOutputRoot();
            buildParameters.BuildinFileRoot = AssetBundleBuilderHelper.GetStreamingAssetsRoot();
            buildParameters.BuildPipeline = buildPipeline.ToString();
            buildParameters.BuildBundleType = (int)EBuildBundleType.AssetBundle;
            buildParameters.BuildTarget = buildTarget;
            buildParameters.PackageName = yooPackageName;
            buildParameters.PackageVersion = DateTime.Now.ToString("yyyy-MM-dd-HHmm");
            buildParameters.EnableSharePackRule = true;
            buildParameters.VerifyBuildingResult = true;
            buildParameters.FileNameStyle = AssetBundleBuilderSetting.GetPackageFileNameStyle(yooPackageName, buildPipeline);
            buildParameters.BuildinFileCopyOption = EBuildinFileCopyOption.ClearAndCopyAll;
            buildParameters.BuildinFileCopyParams = string.Empty;
            buildParameters.CompressOption = AssetBundleBuilderSetting.GetPackageCompressOption(yooPackageName, buildPipeline);
            buildParameters.ClearBuildCacheFiles = false;
            buildParameters.UseAssetDependencyDB = AssetBundleBuilderSetting.GetPackageUseAssetDependencyDB(yooPackageName, buildPipeline);
            buildParameters.BuiltinShadersBundleName = builtinShadersBundleName;
            buildParameters.EncryptionServices = null;

            ScriptableBuildPipeline pipeline = new ScriptableBuildPipeline();
            var buildResult = pipeline.Run(buildParameters, true);
            if (!buildResult.Success)
            {
                error = buildResult.ErrorInfo;
                return false;
            }
            Debug.Log($"YooAsset build success, output: {buildResult.OutputPackageDirectory}");
            return true;
        }
    }
}
