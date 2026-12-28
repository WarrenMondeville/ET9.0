using Godot;

namespace Lemon.Client
{
    public static class GodotIconHelper
    {
        public static Texture2D Load(string iconName)
        {
            if (string.IsNullOrEmpty(iconName))
            {
                return null;
            }
            string path = $"res://Assets/Atlas/Icons/{iconName}.png";
            if (!ResourceLoader.Exists(path))
            {
                return null;
            }
            return ResourceLoader.Load<Texture2D>(path);
        }

        public static void SetIcon(this TextureRect rect, string iconName)
        {
            if (rect == null)
            {
                return;
            }
            rect.Texture = Load(iconName);
        }
    }
}
