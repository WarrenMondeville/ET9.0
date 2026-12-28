using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;

namespace Lemon
{
    [Flags]
    public enum EntityStatus: byte
    {
        None = 0,
        IsFromPool = 1,
        IsRegister = 1 << 1,
        IsNode = 1 << 2,
        IsNew = 1 << 3,
        IsSerilizeWithParent = 1 << 4,
    }

    [MemoryPackable(GenerateType.NoGenerate)]
    public abstract partial class Entity: DisposeObject, IPool
    {
        // 给source generater调用的
        public static T Fetch<T>() where T : Entity
        {
            return ObjectPool.Fetch<T>();
        }
        
        public virtual long GetLongHashCode()
        {
            return this.GetType().TypeHandle.Value.ToInt64();
        }
        
        public virtual long GetNodeLongHashCode(Type type)
        {
            return type.TypeHandle.Value.ToInt64();
        }
        

        [MemoryPackIgnore]
        [BsonIgnore]
        public long InstanceId { get; protected set; }

        [BsonIgnore]
        private EntityStatus status = EntityStatus.None;
        
        protected Entity()
        {
        }

        [MemoryPackIgnore]
        [BsonIgnore]
        public bool IsFromPool
        {
            get => (this.status & EntityStatus.IsFromPool) == EntityStatus.IsFromPool;
            set
            {
                if (value)
                {
                    this.status |= EntityStatus.IsFromPool;
                }
                else
                {
                    this.status &= ~EntityStatus.IsFromPool;
                }
            }
        }

        [BsonIgnore]
        protected bool IsRegister
        {
            get => (this.status & EntityStatus.IsRegister) == EntityStatus.IsRegister;
            set
            {
                if (this.IsRegister == value)
                {
                    return;
                }

                if (value)
                {
                    this.status |= EntityStatus.IsRegister;
                }
                else
                {
                    this.status &= ~EntityStatus.IsRegister;
                }

                if (value)
                {
                    this.RegisterSystem();
                }

            }
        }

        protected virtual void RegisterSystem()
        {
            this.iScene.Fiber.EntitySystem.RegisterSystem(this);
        }

        protected virtual string ViewName
        {
            get
            {
                return this.GetType().FullName;
            }
        }

        [BsonIgnore]
        protected bool IsNode
        {
            get => (this.status & EntityStatus.IsNode) == EntityStatus.IsNode;
            set
            {
                if (value)
                {
                    this.status |= EntityStatus.IsNode;
                }
                else
                {
                    this.status &= ~EntityStatus.IsNode;
                }
            }
        }

        [BsonIgnore]
        protected bool IsNew
        {
            get => (this.status & EntityStatus.IsNew) == EntityStatus.IsNew;
            set
            {
                if (value)
                {
                    this.status |= EntityStatus.IsNew;
                }
                else
                {
                    this.status &= ~EntityStatus.IsNew;
                }
            }
        }
        
        [BsonIgnore]
        public bool IsSerilizeWithParent
        {
            get => (this.status & EntityStatus.IsSerilizeWithParent) == EntityStatus.IsSerilizeWithParent;
            set
            {
                if (value)
                {
                    this.status |= EntityStatus.IsSerilizeWithParent;
                }
                else
                {
                    this.status &= ~EntityStatus.IsSerilizeWithParent;
                }
            }
        }

        [MemoryPackIgnore]
        [BsonIgnore]
        public bool IsDisposed => this.InstanceId == 0;
        
        [BsonIgnore]
        private Entity parent;

        // 可以改变parent，但是不能设置为null
        [MemoryPackIgnore]
        [BsonIgnore]
        public Entity Parent
        {
            get => this.parent;
            protected set
            {
                if (value == null)
                {
                    throw new Exception($"cant set parent null: {this.GetType().FullName}");
                }

                if (value == this)
                {
                    throw new Exception($"cant set parent self: {this.GetType().FullName}");
                }

                // 严格限制parent必须要有iSence,也就是说parent必须在数据树上面
                if (value.IScene == null)
                {
                    throw new Exception($"cant set parent because parent iSence is null: {this.GetType().FullName} {value.GetType().FullName}");
                }

                if (this.parent != null) // 之前有parent
                {
                    // parent相同，不设置
                    if (this.parent == value)
                    {
                        Log.Error($"重复设置了Parent: {this.GetType().FullName} parent: {this.parent.GetType().FullName}");
                        return;
                    }

                    this.parent.RemoveChildNoDispose(this);
                }

                this.parent = value;
                this.IsNode = false;
                this.parent.AddToChildren(this);

                if (this is IScene scene)
                {
                    scene.Fiber = this.parent.iScene.Fiber;
                    this.IScene = scene;
                }
                else
                {
                    this.IScene = this.parent.iScene;
                }

            }
        }

        // 该方法只能在AddNode中调用，其他人不允许调用
        [BsonIgnore]
        private Entity NodeParent
        {
            set
            {
                if (value == null)
                {
                    throw new Exception($"cant set parent null: {this.GetType().FullName}");
                }

                if (value == this)
                {
                    throw new Exception($"cant set parent self: {this.GetType().FullName}");
                }

                // 严格限制parent必须要有iSence,也就是说parent必须在数据树上面
                if (value.IScene == null)
                {
                    throw new Exception($"cant set parent because parent iSence is null: {this.GetType().FullName} {value.GetType().FullName}");
                }

                if (this.parent != null) // 之前有parent
                {
                    // parent相同，不设置
                    if (this.parent == value)
                    {
                        Log.Error($"重复设置了Parent: {this.GetType().FullName} parent: {this.parent.GetType().FullName}");
                        return;
                    }

                    this.parent.RemoveNodeNoDispose(this);
                }

                this.parent = value;
                this.IsNode = true;
                this.parent.AddToNodes(this);
                
                if (this is IScene scene)
                {
                    scene.Fiber = this.parent.iScene.Fiber;
                    this.IScene = scene;
                }
                else
                {
                    this.IScene = this.parent.iScene;
                }
            }
        }

        public T GetParent<T>() where T : Entity
        {
            return this.Parent as T;
        }

        [BsonIgnoreIfDefault]
        [BsonDefaultValue(0L)]
        [BsonElement]
        [BsonId]
        public long Id { get; protected set; }

        [BsonIgnore]
        protected IScene iScene;

        [MemoryPackIgnore]
        [BsonIgnore]
        public IScene IScene
        {
            get
            {
                return this.iScene;
            }
            protected set
            {
                if (value == null)
                {
                    throw new Exception($"iScene cant set null: {this.GetType().FullName}");
                }

                if (this.iScene == value)
                {
                    return;
                }

                if (this.iScene != null)
                {
                    this.iScene = value;
                    return;
                }

                this.iScene = value;
                
                if (this.InstanceId == 0)
                {
                    this.InstanceId = IdGenerater.Instance.GenerateInstanceId();
                }

                this.IsRegister = true;

                // 反序列化出来的需要设置父子关系
                if (this.nodes != null)
                {
                    foreach ((long _, Entity node) in this.nodes)
                    {
                        node.IsNode = true;
                        node.parent = this;
                        node.IScene = this.iScene;
                    }
                }

                if (this.children != null)
                {
                    foreach ((long _, Entity child) in this.children)
                    {
                        child.IsNode = false;
                        child.parent = this;
                        child.IScene = this.iScene;
                    }
                }
                    
                if (!this.IsNew)
                {
                    if (this is IDeserialize iDeserialize)
                    {
                        iDeserialize.Deserialize();
                    }
                }
            }
        }

        [MemoryPackInclude]
        [BsonElement]
        [BsonIgnoreIfNull]
        protected ChildrenCollection children;

        [MemoryPackIgnore]
        [BsonIgnore]
        public ChildrenCollection Children
        {
            get
            {
                return this.children ??= ObjectPool.Fetch<ChildrenCollection>();
            }
        }

        private void AddToChildren(Entity entity)
        {
            this.Children.Add(entity.Id, entity);
        }

        private void RemoveChildNoDispose(Entity entity)
        {
            if (this.children == null)
            {
                return;
            }

            if (!this.children.Remove(entity.Id))
            {
                return;
            }

            if (this.children.Count == 0)
            {
                this.children.Dispose();
                this.children = null;
            }
        }

        [MemoryPackInclude]
        [BsonElement]
        [BsonIgnoreIfNull]
        protected NodesCollection nodes;

        [MemoryPackIgnore]
        [BsonIgnore]
        public NodesCollection Nodes
        {
            get
            {
                return this.nodes ??= ObjectPool.Fetch<NodesCollection>();
            }
        }

        public int NodesCount()
        {
            if (this.nodes == null)
            {
                return 0;
            }
            return this.nodes.Count;
        }
        
        public int ChildrenCount()
        {
            if (this.children == null)
            {
                return 0;
            }
            return this.children.Count;
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }

            this.IsRegister = false;
            this.InstanceId = 0;

            // 清理Children
            if (this.children != null)
            {
                foreach (Entity child in this.children.Values)
                {
                    child.Dispose();
                }

                this.children.Dispose();
                this.children = null;
            }

            // 清理Node
            if (this.nodes != null)
            {
                foreach (var kv in this.nodes)
                {
                    kv.Value.Dispose();
                }

                this.nodes.Dispose();
                this.nodes = null;
            }

            // 触发Destroy事件
            if (this is IDestroy iDestroy)
            {
                iDestroy.Destroy();
            }

            this.iScene = null;

            if (this.parent != null && !this.parent.IsDisposed)
            {
                if (this.IsNode)
                {
                    this.parent.RemoveNodeNoDispose(this);
                }
                else
                {
                    this.parent.RemoveChildNoDispose(this);
                }
            }

            this.parent = null;

            base.Dispose();
            
            // 把status字段除了IsFromPool其它的status标记都还原
            bool isFromPool = this.IsFromPool;
            this.status = EntityStatus.None;
            this.IsFromPool = isFromPool;
            
            ObjectPool.Recycle(this);
        }

        private void AddToNodes(Entity node)
        {
            this.Nodes.Add(node.GetLongHashCode(), node);
        }

        private void RemoveNodeNoDispose(Entity node)
        {
            if (this.nodes == null)
            {
                return;
            }

            if (!this.nodes.Remove(node.GetLongHashCode()))
            {
                return;
            }

            if (this.nodes.Count == 0)
            {
                this.nodes.Dispose();
                this.nodes = null;
            }
        }

        public K GetChild<K>(long id) where K : Entity
        {
            if (this.children == null)
            {
                return null;
            }

            this.children.TryGetValue(id, out Entity child);
            return child as K;
        }

        public void RemoveChild(long id)
        {
            if (this.children == null)
            {
                return;
            }

            if (!this.children.Remove(id, out Entity child))
            {
                return;
            }
            
            if (this.children.Count == 0)
            {
                this.children.Dispose();
                this.children = null;
            }
            
            child.Dispose();
        }

        public void RemoveNode<K>() where K : Entity
        {
            if (this.IsDisposed)
            {
                return;
            }

            if (this.nodes == null)
            {
                return;
            }

            Type type = typeof (K);

            if (this.nodes.Remove(this.GetNodeLongHashCode(type), out Entity c))
            {
                c.Dispose();
            }
        }

        public void RemoveNode(Type type)
        {
            if (this.IsDisposed)
            {
                return;
            }
            
            if (this.nodes == null)
            {
                return;
            }

            if (this.nodes.Remove(this.GetNodeLongHashCode(type), out Entity c))
            {
                c.Dispose();
            }
        }

        public K GetNode<K>() where K : Entity
        {
            if (this.nodes == null)
            {
                return null;
            }

            // 如果有IGetNode接口，则触发GetNodeSystem
            if (this is IGetNodeSys iGetNodeSys)
            {
                iGetNodeSys.GetNodeSys(typeof(K));
            }
            
            Entity node;
            if (!this.nodes.TryGetValue(this.GetNodeLongHashCode(typeof (K)), out node))
            {
                return default;
            }

            return (K) node;
        }

        public Entity GetNode(Type type)
        {
            if (this.nodes == null)
            {
                return null;
            }

            // 如果有IGetNode接口，则触发GetNodeSystem
            // 这个要在tryget之前调用，因为有可能nodes没有，但是执行GetNodeSystem后又有了
            if (this is IGetNodeSys iGetNodeSys)
            {
                iGetNodeSys.GetNodeSys(type);
            }
            
            Entity node;
            if (!this.nodes.TryGetValue(this.GetNodeLongHashCode(type), out node))
            {
                return null;
            }

            return node;
        }

        private static Entity Create(Type type, bool isFromPool)
        {
            Entity node = (Entity) ObjectPool.Fetch(type, isFromPool);

            node.IsFromPool = isFromPool;
            node.IsNew = true;
            node.Id = 0;
            return node;
        }

        public Entity AddNode(Entity node)
        {
            Type type = node.GetType();
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            node.NodeParent = this;

            return node;
        }

        public Entity AddNode(Type type, bool isFromPool = false)
        {
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = this.Id;
            node.NodeParent = this;
            if (node is IAwake awake)
            {
                awake.Awake();
            }

            return node;
        }

        public K AddNodeWithId<K>(long id, bool isFromPool = false) where K : Entity, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake awake)
            {
                awake.Awake();
            }

            return node as K;
        }

        public K AddNodeWithId<K, P1>(long id, P1 p1, bool isFromPool = false) where K : Entity, IAwake<P1>, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake<P1> awake)
            {
                awake.Awake(p1);
            }

            return node as K;
        }

        public K AddNodeWithId<K, P1, P2>(long id, P1 p1, P2 p2, bool isFromPool = false) where K : Entity, IAwake<P1, P2>, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake<P1, P2> awake)
            {
                awake.Awake(p1, p2);
            }

            return node as K;
        }

        public K AddNodeWithId<K, P1, P2, P3>(long id, P1 p1, P2 p2, P3 p3, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3>, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake<P1, P2, P3> awake)
            {
                awake.Awake(p1, p2, p3);
            }

            return node as K;
        }

        public K AddNodeWithId<K, P1, P2, P3, P4>(long id, P1 p1, P2 p2, P3 p3, P4 p4, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3, P4>, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake<P1, P2, P3, P4> awake)
            {
                awake.Awake(p1, p2, p3, p4);
            }

            return node as K;
        }

        public K AddNodeWithId<K, P1, P2, P3, P4, P5>(long id, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3, P4, P5>, new()
        {
            Type type = typeof (K);
            if (this.nodes != null && this.nodes.ContainsKey(this.GetNodeLongHashCode(type)))
            {
                throw new Exception($"entity already has node: {type.FullName}");
            }

            Entity node = Create(type, isFromPool);
            node.Id = id;
            node.NodeParent = this;
            if (node is IAwake<P1, P2, P3, P4, P5> awake)
            {
                awake.Awake(p1, p2, p3, p4, p5);
            }

            return node as K;
        }

        public K AddNode<K>(bool isFromPool = false) where K : Entity, new()
        {
            return this.AddNodeWithId<K>(this.Id, isFromPool);
        }

        public K AddNode<K, P1>(P1 p1, bool isFromPool = false) where K : Entity, IAwake<P1>, new()
        {
            return this.AddNodeWithId<K, P1>(this.Id, p1, isFromPool);
        }

        public K AddNode<K, P1, P2>(P1 p1, P2 p2, bool isFromPool = false) where K : Entity, IAwake<P1, P2>, new()
        {
            return this.AddNodeWithId<K, P1, P2>(this.Id, p1, p2, isFromPool);
        }

        public K AddNode<K, P1, P2, P3>(P1 p1, P2 p2, P3 p3, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3>, new()
        {
            return this.AddNodeWithId<K, P1, P2, P3>(this.Id, p1, p2, p3, isFromPool);
        }

        public K AddNode<K, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3, P4>, new()
        {
            return this.AddNodeWithId<K, P1, P2, P3, P4>(this.Id, p1, p2, p3, p4, isFromPool);
        }

        public K AddNode<K, P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3, P4, P5>, new()
        {
            return this.AddNodeWithId<K, P1, P2, P3, P4, P5>(this.Id, p1, p2, p3, p4, p5, isFromPool);
        }

        public Entity AddChild(Entity entity)
        {
            entity.Parent = this;
            return entity;
        }

        public T AddChild<T>(bool isFromPool = false) where T : Entity
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake awake)
            {
                awake.Awake();
            }
            return node;
        }

        public T AddChild<T, A>(A a, bool isFromPool = false) where T : Entity, IAwake<A>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake<A> awake)
            {
                awake.Awake(a);
            }
            return node;
        }

        public T AddChild<T, A, B>(A a, B b, bool isFromPool = false) where T : Entity, IAwake<A, B>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake<A, B> awake)
            {
                awake.Awake(a, b);
            }
            return node;
        }

        public T AddChild<T, A, B, C>(A a, B b, C c, bool isFromPool = false) where T : Entity, IAwake<A, B, C>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake<A, B, C> awake)
            {
                awake.Awake(a, b, c);
            }
            return node;
        }

        public T AddChild<T, A, B, C, D>(A a, B b, C c, D d, bool isFromPool = false) where T : Entity, IAwake<A, B, C, D>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake<A, B, C, D> awake)
            {
                awake.Awake(a, b, c, d);
            }
            return node;
        }

        public T AddChild<T, A, B, C, D, E>(A a, B b, C c, D d, E e, bool isFromPool = false) where T : Entity, IAwake<A, B, C, D, E>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = IdGenerater.Instance.GenerateId();
            node.Parent = this;

            if (node is IAwake<A, B, C, D, E> awake)
            {
                awake.Awake(a, b, c, d, e);
            }
            return node;
        }

        public T AddChildWithId<T>(long id, bool isFromPool = false) where T : Entity
        {
            Type type = typeof (T);
            T node = Entity.Create(type, isFromPool) as T;
            node.Id = id;
            node.Parent = this;
            if (node is IAwake awake)
            {
                awake.Awake();
            }
            return node;
        }

        public T AddChildWithId<T, A>(long id, A a, bool isFromPool = false) where T : Entity, IAwake<A>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = id;
            node.Parent = this;

            if (node is IAwake<A> awake)
            {
                awake.Awake(a);
            }
            return node;
        }

        public T AddChildWithId<T, A, B>(long id, A a, B b, bool isFromPool = false) where T : Entity, IAwake<A, B>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = id;
            node.Parent = this;

            if (node is IAwake<A, B> awake)
            {
                awake.Awake(a, b);
            }
            return node;
        }

        public T AddChildWithId<T, A, B, C>(long id, A a, B b, C c, bool isFromPool = false) where T : Entity, IAwake<A, B, C>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = id;
            node.Parent = this;

            if (node is IAwake<A, B, C> awake)
            {
                awake.Awake(a, b, c);
            }
            return node;
        }

        public T AddChildWithId<T, A, B, C, D>(long id, A a, B b, C c, D d, bool isFromPool = false) where T : Entity, IAwake<A, B, C, D>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = id;
            node.Parent = this;

            if (node is IAwake<A, B, C, D> awake)
            {
                awake.Awake(a, b, c, d);
            }
            return node;
        }

        public T AddChildWithId<T, A, B, C, D, E>(long id, A a, B b, C c, D d, E e, bool isFromPool = false) where T : Entity, IAwake<A, B, C, D, E>
        {
            Type type = typeof (T);
            T node = (T) Entity.Create(type, isFromPool);
            node.Id = id;
            node.Parent = this;

            if (node is IAwake<A, B, C, D, E> awake)
            {
                awake.Awake(a, b, c, d, e);
            }
            return node;
        }

        public override void BeginInit()
        {
            // 如果没有挂到树上，不用执行SerializeSystem
            if (this.iScene == null)
            {
                return;
            }
            
            if (this is not ISerializeToEntity && !this.IsSerilizeWithParent)
            {
                return;
            }
            
            if (this is ISerialize iSerialize)
            {
                iSerialize.Serialize();
            }
            
            if (this.nodes != null && this.nodes.Count != 0)
            {
                foreach ((long _, Entity entity) in this.nodes)
                {
                    entity.BeginInit();
                }
            }

            if (this.children != null && this.children.Count != 0)
            {
                foreach ((long _, Entity entity) in this.children)
                {
                    entity.BeginInit();
                }
            }
        }
    }
}
