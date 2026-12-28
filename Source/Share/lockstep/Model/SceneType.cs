namespace Lemon
{
    public static partial class SceneType
    {
        // 帧同步纤程（服务端）
        public const int LSRoomRoot = PackageType.LockStep * 1000 + 1;
        public const int LSMatch = PackageType.LockStep * 1000 + 3;
        public const int LSMap = PackageType.LockStep * 1000 + 4;

        // 帧同步世界的场景类型，只用于 LSWorld.SceneType（不是纤程类型）
        public const int LSLockStepServer = PackageType.LockStep * 1000 + 5;
        public const int LSLockStepClient = PackageType.LockStep * 1000 + 21;
    }
}
