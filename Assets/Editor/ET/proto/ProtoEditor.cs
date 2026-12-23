using UnityEditor;

namespace ET
{
    public static class ProtoEditor
    {
        [MenuItem("ET/Proto/Proto2CS")]
        public static void Run()
        {
            // 工具产物不入库：首次使用或工具源码改动后自动构建
            if (!ToolBuildHelper.EnsureBuilt(ToolBuildHelper.ProtoTool))
            {
                UnityEngine.Debug.LogError("ET/Proto/Proto2CS failed: tool build error, see console");
                return;
            }

            System.Diagnostics.Process process = ProcessHelper.DotNet("./Source/Tools/proto/Exe/ET.Proto2CS.dll", "./", true);
            UnityEngine.Debug.Log(process.StandardOutput.ReadToEnd());
            UnityEngine.Debug.Log(process.StandardError.ReadToEnd());
            AssetDatabase.Refresh();
        }

        //快速创建 Proto 文件
        [MenuItem("Assets/Create/ET/Create Proto")]
        static void GenerateProto()
        {
            ProjectWindowUtil.CreateAssetWithContent(
                "Temp.proto",
                "syntax = \"proto3\";\n\npackage ET;\n\n// *************************\n// ******* XXXX *********\n// *************************\n\n\n"
            );
        }

        public static void Init()
        {
            Run();
        }
    }
}
