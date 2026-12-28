using Godot;
using Unity.Mathematics;

namespace Lemon.Client
{
    /// <summary>
    /// 模型坐标（Unity 左手系：+Z 前）与 Godot 坐标（右手系：-Z 前）之间的唯一转换点。
    /// logic / 协议 / 服务端坐标全部保持原值，只在写入 Node3D 或读取射线结果时转换。
    /// </summary>
    public static class GodotMath
    {
        public static Vector3 ToGodot(float3 p)
        {
            return new Vector3(p.x, p.y, -p.z);
        }

        public static float3 ToLemon(Vector3 p)
        {
            return new float3(p.X, p.Y, -p.Z);
        }

        public static Quaternion ToGodot(quaternion q)
        {
            float x = q.value.x;
            float y = q.value.y;
            float z = q.value.z;
            float w = q.value.w;
            if (x == 0f && y == 0f && z == 0f && w == 0f)
            {
                return Quaternion.Identity;
            }
            return new Quaternion(-x, -y, z, w).Normalized();
        }

        public static Vector3 ToGodot(float3 direction, bool isDirection)
        {
            return isDirection ? new Vector3(direction.x, direction.y, -direction.z) : ToGodot(direction);
        }
    }
}
