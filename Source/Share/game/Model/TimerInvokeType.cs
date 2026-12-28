namespace Lemon
{
    public static partial class TimerInvokeType
    {
        public const int AccountSessionChekOutTime = PackageType.Game * 1000 + 1;
        public const int SaveChangeDBData = PackageType.Game * 1000 + 2;
        public const int BattleRound = PackageType.Game * 1000 + 3;
        public const int MakeQueueOver = PackageType.Game * 1000 + 4;
        public const int MakeQueueUI = PackageType.Game * 1000 + 5;
        public const int RankUI = PackageType.Game * 1000 + 6;
        public const int PlayerOfflineOutTime = PackageType.Game * 1000 + 7;
    }
}
