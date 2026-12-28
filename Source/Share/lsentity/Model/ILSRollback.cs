namespace Lemon
{
    /// <summary>
    /// 回滚标记，实现该接口的实体（通常客户端表现层）在回滚后会被重新同步一次表现。
    /// 遍历逻辑见 LSClientHelper.RunLSRollbackSystem。
    /// </summary>
    public interface ILSRollback
    {
        void LSRollback();
    }
}
