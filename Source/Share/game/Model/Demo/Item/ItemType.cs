namespace Lemon
{
    /// <summary>
    /// 物品类型
    /// </summary>
    public enum ItemType
    {
        Weapon = 0, //武器
        Armor = 1, //防具
        Ring = 2, //戒指
        Prop = 3, //道具
    }

    /// <summary>
    /// 物品操作指令
    /// </summary>
    public enum ItemOp
    {
        Add = 0, //增加物品
        Remove = 1, //移除物品
    }

    public enum ItemQuality
    {
        General,
        Good,
        Excellent,
        Epic,
        Legend,
    }

    /// <summary>
    /// 物品容器类型
    /// </summary>
    public enum ItemContainerType
    {
        Bag, //背包容器
        Equip, //游戏角色转配容器
    }
}