using Godot;

namespace Lemon
{
    public static class Define
    {
        public const string CodeDir = "Assets/Res/Code";
        public const string BuildOutputDir = "Temp/Bin/Debug";

        public static bool IsDebug =
#if DEBUG
            true;
#else
            false;
#endif

        public static bool IsAsync = true;

        public static bool IsEditor = false;

        public static bool EnableView = false;

        public static bool EnableIL2CPP = false;

        public static void Init()
        {
            IsEditor = OS.HasFeature("editor");
        }
    }
}
