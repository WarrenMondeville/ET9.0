using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ET
{
    /// <summary>
    /// 构建 Source/Tools 下的外部 dotnet 工具（excel / proto）。
    /// 工具产物（Source/Tools/&lt;tool&gt;/Exe）不入库，首次使用或工具源码变更后用这里保证存在。
    /// </summary>
    public static class ToolBuildHelper
    {
        public const string ExcelTool = "excel";
        public const string ProtoTool = "proto";

        [MenuItem("ET/Tools/Rebuild Tools")]
        public static void RebuildAll()
        {
            bool ok = EnsureBuilt(ExcelTool, true) && EnsureBuilt(ProtoTool, true);
            AssetDatabase.Refresh();
            Debug.Log(ok? "Rebuild Tools finish" : "Rebuild Tools failed, see console");
        }

        /// <summary>
        /// 保证工具的 Exe/&lt;dllName&gt; 存在。缺失或 force 时执行 dotnet build。
        /// </summary>
        public static bool EnsureBuilt(string tool, bool force = false)
        {
            string projectPath = GetToolProjectPath(tool);
            string dllPath = GetToolDllPath(tool);
            if (!force && File.Exists(dllPath))
            {
                return true;
            }

            if (!File.Exists(projectPath))
            {
                Debug.LogError($"[ToolBuildHelper] tool project not found: {projectPath}");
                return false;
            }

            string repoRoot = GetRepoRoot();
            Debug.Log($"[ToolBuildHelper] building {projectPath}");
            StringBuilder output = new();
            bool ok = Run("dotnet", $"build \"{projectPath}\" -v m -nologo", repoRoot, output);
            if (!ok || !File.Exists(dllPath))
            {
                Debug.LogError($"[ToolBuildHelper] build failed: {projectPath}\n{output}");
                return false;
            }

            Debug.Log($"[ToolBuildHelper] built: {dllPath}\n{output}");
            return true;
        }

        public static string GetToolProjectPath(string tool)
        {
            string projectName = tool == ExcelTool? "ET.ExcelExporter" : "ET.Proto2CS";
            return Path.Combine(GetRepoRoot(), "Source", "Tools", tool, $"{projectName}.csproj");
        }

        public static string GetToolDllPath(string tool)
        {
            string dllName = tool == ExcelTool? "ET.ExcelExporter.dll" : "ET.Proto2CS.dll";
            return Path.Combine(GetRepoRoot(), "Source", "Tools", tool, "Exe", dllName);
        }

        public static string GetRepoRoot()
        {
            // Application.dataPath = <repo>/Assets
            return Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        }

        private static bool Run(string exe, string arguments, string workingDirectory, StringBuilder output)
        {
            try
            {
                ProcessStartInfo info = new()
                {
                    FileName = exe,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                using Process process = new();
                process.StartInfo = info;
                process.OutputDataReceived += (_, args) => { if (args.Data != null) { lock (output) { output.AppendLine(args.Data); } } };
                process.ErrorDataReceived += (_, args) => { if (args.Data != null) { lock (output) { output.AppendLine(args.Data); } } };
                if (!process.Start())
                {
                    return false;
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch (Exception e)
            {
                lock (output)
                {
                    output.AppendLine(e.ToString());
                }
                return false;
            }
        }
    }
}
