namespace Lemon
{
    /// <summary>
    /// 帧内逻辑更新标记，实现该接口的 LSEntity 会被 LSWorld 每帧驱动 LSUpdate。
    /// </summary>
    public interface ILSUpdate
    {
        void LSUpdate();
    }
}
