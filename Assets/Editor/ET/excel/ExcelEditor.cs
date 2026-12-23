using UnityEditor;

namespace ET
{
    public static class ExcelEditor
    {
        [MenuItem("ET/Excel/ExcelExporter")]
        public static void Run()
        {
            // 工具产物不入库：首次使用或工具源码改动后自动构建
            if (!ToolBuildHelper.EnsureBuilt(ToolBuildHelper.ExcelTool))
            {
                UnityEngine.Debug.LogError("ET/Excel/ExcelExporter failed: tool build error, see console");
                return;
            }

            System.Diagnostics.Process process = ProcessHelper.DotNet("./Source/Tools/excel/Exe/ET.ExcelExporter.dll", "./", true);
            UnityEngine.Debug.Log(process.StandardOutput.ReadToEnd());
            UnityEngine.Debug.Log(process.StandardError.ReadToEnd());
            AssetDatabase.Refresh();
        }

        public static void Init()
        {
            Run();
        }
    }
}
