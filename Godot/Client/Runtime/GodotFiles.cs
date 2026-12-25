using Godot;

namespace ET.GodotClient
{
    public static class GodotFiles
    {
        public static bool Exists(string resPath)
        {
            return FileAccess.FileExists(resPath);
        }

        public static byte[] ReadBytes(string resPath)
        {
            if (!FileAccess.FileExists(resPath))
            {
                throw new System.IO.FileNotFoundException($"godot resource not found: {resPath}");
            }
            return FileAccess.GetFileAsBytes(resPath);
        }

        public static string ReadText(string resPath)
        {
            if (!FileAccess.FileExists(resPath))
            {
                throw new System.IO.FileNotFoundException($"godot resource not found: {resPath}");
            }
            return FileAccess.GetFileAsString(resPath);
        }

        public static string ConfigBytesPath(string configName)
        {
            return $"res://Assets/Config/Bytes/{GodotBootConfig.ConfigMode}/{configName}.bytes";
        }
    }
}
