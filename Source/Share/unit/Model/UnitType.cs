namespace Lemon
{
    public static partial class UnitType
    {
        // 必须与 UnitConfig.Type 的配置值一致，AOI/视野通知等逻辑通过 Unit.Type() 与之比较。
        public const int Player = 1;
        public const int Monster = 2;
        public const int NPC = 3;
    }
}