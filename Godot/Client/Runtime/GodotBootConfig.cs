using System;
using System.Text.Json;
using Godot;

namespace ET.GodotClient
{
    public static class GodotBootConfig
    {
        public static string ConfigMode = "c";
        public static string SceneName = "StateSync";
        public static string LoginAddress = "127.0.0.1:10106";
        public static int LogLevel = 0;
        public static string Smoke = "";
        public static string Account = "godot_smoke";
        public static string Password = "123456";
        public static string ScreenshotPath = "";

        public static void Load(string[] args)
        {
            string path = "res://Config/boot.json";
            if (FileAccess.FileExists(path))
            {
                try
                {
                    string text = FileAccess.GetFileAsString(path);
                    using JsonDocument doc = JsonDocument.Parse(text);
                    JsonElement root = doc.RootElement;
                    ConfigMode = ReadString(root, "codeMode", ConfigMode);
                    SceneName = ReadString(root, "sceneName", SceneName);
                    LoginAddress = ReadString(root, "loginAddress", LoginAddress);
                    if (root.TryGetProperty("logLevel", out JsonElement logLevel) && logLevel.TryGetInt32(out int lv))
                    {
                        LogLevel = lv;
                    }
                    Smoke = ReadString(root, "smoke", Smoke);
                }
                catch (Exception e)
                {
                    GD.PushError($"read boot.json failed: {e}");
                }
            }

            foreach (string arg in args)
            {
                if (!arg.StartsWith("--", StringComparison.Ordinal))
                {
                    continue;
                }
                int index = arg.IndexOf('=');
                if (index < 0)
                {
                    continue;
                }
                string key = arg.Substring(2, index - 2);
                string value = arg.Substring(index + 1);
                switch (key.ToLowerInvariant())
                {
                    case "codemode":
                        ConfigMode = value;
                        break;
                    case "scenename":
                        SceneName = value;
                        break;
                    case "loginaddress":
                        LoginAddress = value;
                        break;
                    case "loglevel":
                        int.TryParse(value, out LogLevel);
                        break;
                    case "smoke":
                        Smoke = value;
                        break;
                    case "account":
                        Account = value;
                        break;
                    case "password":
                        Password = value;
                        break;
                    case "screenshot":
                        ScreenshotPath = value;
                        break;
                }
            }
        }

        private static string ReadString(JsonElement root, string name, string defaultValue)
        {
            if (root.TryGetProperty(name, out JsonElement element) && element.ValueKind == JsonValueKind.String)
            {
                return element.GetString();
            }
            return defaultValue;
        }
    }
}
