using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ET
{
    public static class AssemblyTool
    {
        /// <summary>
        /// 程序集名字数组
        /// </summary>
        public static readonly string[] DllNames = { "ET.Hotfix", "ET.HotfixView", "ET.Model", "ET.ModelView" };

        /// <summary>
        /// 菜单和快捷键编译按钮
        /// </summary>
        [MenuItem("ET/Loader/Compile _F6", false, ETMenuItemPriority.Compile)]
        static void MenuItemOfCompile()
        {
            // 强制刷新一下，防止关闭auto refresh，文件修改时间不准确
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            DoCompile();
        }

        /// <summary>
        /// 菜单和快捷键热重载按钮
        /// </summary>
        [MenuItem("ET/Loader/Reload _F7", false, ETMenuItemPriority.Compile)]
        static void MenuItemOfReload()
        {
            if (Application.isPlaying)
            {
                CodeLoader.Instance?.Reload();
            }
        }

        /// <summary>
        /// 执行编译代码流程
        /// </summary>
        public static void DoCompile()
        {
            // 强制刷新一下，防止关闭auto refresh，编译出老代码
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string buildScript = Path.Combine(repoRoot, "Source", "build-client.ps1");
            if (!File.Exists(buildScript))
            {
                Log.Error($"Compile failed: build script not found: {buildScript}");
                return;
            }

            string unityManagedDir = Path.Combine(EditorApplication.applicationContentsPath, "Managed", "UnityEngine");
            bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            string executable = isWindows ? "powershell.exe" : "/usr/local/bin/pwsh";
            // Play 状态下只更新热更 bytes，避免覆盖 Editor 插件触发域重载；非 Play 时完整构建并部署
            string hotfixOnlyArg = Application.isPlaying ? " -HotfixOnly" : string.Empty;
            string arguments = isWindows
                    ? $"-NoProfile -ExecutionPolicy Bypass -File \"{buildScript}\" -UnityManagedDir \"{unityManagedDir}\"{hotfixOnlyArg}"
                    : $"-NoProfile -File \"{buildScript}\" -UnityManagedDir \"{unityManagedDir}\"{hotfixOnlyArg}";

            bool isCompileOk = RunBuildScript(executable, arguments, repoRoot, out string output);
            if (!isCompileOk)
            {
                Log.Error($"Compile failed!\n{output}");
                return;
            }

            Log.Info("Compile Finish!");

            // build-client.ps1 已部署 Editor/Runtime DLL 与热更 bytes，刷新资源数据库让 Unity 重新导入
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }

        /// <summary>
        /// 执行外部构建脚本并收集输出
        /// </summary>
        private static bool RunBuildScript(string executable, string arguments, string workingDirectory, out string output)
        {
            StringBuilder outputBuilder = new();
            try
            {
                ProcessStartInfo startInfo = new()
                {
                    FileName = executable,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                using Process process = new();
                process.StartInfo = startInfo;
                process.OutputDataReceived += (_, args) =>
                {
                    if (args.Data == null)
                    {
                        return;
                    }
                    lock (outputBuilder)
                    {
                        outputBuilder.AppendLine(args.Data);
                    }
                };
                process.ErrorDataReceived += (_, args) =>
                {
                    if (args.Data == null)
                    {
                        return;
                    }
                    lock (outputBuilder)
                    {
                        outputBuilder.AppendLine(args.Data);
                    }
                };

                EditorUtility.DisplayProgressBar("Compiling Scripts", "Building client DLLs...", 0.5f);
                if (!process.Start())
                {
                    output = $"failed to start build process: {executable} {arguments}";
                    return false;
                }
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();
                // 等待异步输出读取完成
                process.WaitForExit();

                lock (outputBuilder)
                {
                    output = outputBuilder.ToString();
                }
                return process.ExitCode == 0;
            }
            catch (Exception e)
            {
                output = e.ToString();
                return false;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }
    }
}
