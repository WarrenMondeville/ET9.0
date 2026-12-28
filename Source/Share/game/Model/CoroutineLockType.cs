namespace Lemon
{
    public static partial class CoroutineLockType
    {
        public const int DB = PackageType.Game * 1000 + 1;
        public const int LoginGate = PackageType.Game * 1000 + 2;
        public const int LoginAccount = PackageType.Game * 1000 + 3;
        public const int LoginCenterLock = PackageType.Game * 1000 + 4;
        public const int CreateRole = PackageType.Game * 1000 + 5;
        public const int LoginRealm = PackageType.Game * 1000 + 6;
    }
}
