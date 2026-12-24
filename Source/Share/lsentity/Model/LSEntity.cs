using System;

namespace ET
{
    /// <summary>
    /// 帧同步逻辑实体的基类。
    ///
    /// 与普通 Entity 的差异：
    /// 1. 组件/子实体的 id 由 LSWorld 的 idGenerator 生成，保证客户端与服务端一致；
    /// 2. 组件/子实体的 key 用 Type.FullName 的稳定 hash（见 LSEntityTypeHash），保证快照逐字节可比；
    /// 3. 只有实现 ILSUpdate 的实体会进入 LSWorld 的帧更新队列，不进入 Fiber 的 EntitySystem。
    ///
    /// 快照序列化走 Bson（MongoHelper），与 ET9.0 的实体序列化路径一致，能完整保留 Id。
    /// </summary>
    public abstract partial class LSEntity: Entity
    {
        public new K AddComponent<K>(bool isFromPool = false) where K : LSEntity, new()
        {
            return this.AddComponentWithId<K>(this.GetId(), isFromPool);
        }

        public new K AddComponent<K, P1>(P1 p1, bool isFromPool = false) where K : LSEntity, IAwake<P1>, new()
        {
            return this.AddComponentWithId<K, P1>(this.GetId(), p1, isFromPool);
        }

        public new K AddComponent<K, P1, P2>(P1 p1, P2 p2, bool isFromPool = false) where K : LSEntity, IAwake<P1, P2>, new()
        {
            return this.AddComponentWithId<K, P1, P2>(this.GetId(), p1, p2, isFromPool);
        }

        public new T AddChild<T>(bool isFromPool = false) where T : LSEntity
        {
            return this.AddChildWithId<T>(this.GetId(), isFromPool);
        }

        public new T AddChild<T, A>(A a, bool isFromPool = false) where T : LSEntity, IAwake<A>
        {
            return this.AddChildWithId<T, A>(this.GetId(), a, isFromPool);
        }

        public new T AddChild<T, A, B>(A a, B b, bool isFromPool = false) where T : LSEntity, IAwake<A, B>
        {
            return this.AddChildWithId<T, A, B>(this.GetId(), a, b, isFromPool);
        }

        // LSEntity 自身跟组件都是 LSEntity，所以这里两个实现一样
        public override long GetLongHashCode()
        {
            return LSEntityTypeHash.Get(this.GetType());
        }

        public override long GetComponentLongHashCode(Type type)
        {
            return LSEntityTypeHash.Get(type);
        }

        protected override void RegisterSystem()
        {
            if (this is not ILSUpdate)
            {
                return;
            }

            if (this.IScene is not LSWorld lsWorld)
            {
                return;
            }

            lsWorld.RegisterSystem(this);
        }
    }
}
