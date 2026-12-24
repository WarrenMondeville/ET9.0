using System;
using MongoDB.Bson.Serialization.Attributes;
using TrueSync;

namespace ET
{
    public static class LSWorldSystem
    {
        public static LSWorld LSWorld(this LSEntity entity)
        {
            return entity.IScene as LSWorld;
        }

        public static long GetId(this LSEntity entity)
        {
            return entity.LSWorld().GetId();
        }

        public static TSRandom GetRandom(this LSEntity entity)
        {
            return entity.LSWorld().Random;
        }
    }

    /// <summary>
    /// 帧同步世界。既是 Entity（可作为 Room 的子实体），又是 IScene（LSEntity 的数据宿主）。
    /// 快照序列化走 Bson（与 Unit 传输一致），能保留实体 Id；见 RoomSystem.SaveLSWorld。
    /// </summary>
    public partial class LSWorld: Entity, IScene
    {
        public LSWorld()
        {
        }

        public LSWorld(int sceneType)
        {
            this.Id = this.GetId();

            this.SceneType = sceneType;
        }

        private readonly LSUpdater updater = new();

        [BsonIgnore]
        public Fiber Fiber { get; set; }

        [BsonElement]
        private long idGenerator;

        public long GetId()
        {
            return ++this.idGenerator;
        }

        [BsonIgnore]
        public TSRandom Random { get; set; }

        [BsonIgnore]
        public int SceneType { get; set; }

        public int Frame { get; set; }

        public void Update()
        {
            this.updater.Update();
            ++this.Frame;
        }

        public void RegisterSystem(LSEntity entity)
        {
            this.updater.Add(entity);
        }

        // lsworld 自己时是 IScene，但组件是 LSEntity，所以这里两个 get hash code 的实现不一样
        public override long GetLongHashCode()
        {
            return LSEntityTypeHash.Get(this.GetType());
        }

        public override long GetComponentLongHashCode(Type type)
        {
            return LSEntityTypeHash.Get(type);
        }

        public new K AddComponent<K>(bool isFromPool = false) where K : LSEntity, new()
        {
            return this.AddComponentWithId<K>(this.GetId(), isFromPool);
        }

        public new K AddComponent<K, P1>(P1 p1, bool isFromPool = false) where K : LSEntity, IAwake<P1>, new()
        {
            return this.AddComponentWithId<K, P1>(this.GetId(), p1, isFromPool);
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
    }
}
