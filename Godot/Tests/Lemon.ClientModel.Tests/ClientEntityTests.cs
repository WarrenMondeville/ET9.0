using System;
using Lemon.Client;
using NUnit.Framework;

namespace Lemon.ClientTests
{
    /// <summary>
    /// 客户端 ECS 基础行为：客户端组件树的建立、Entity 生命周期、EntityRef 失效语义。
    ///
    /// 为什么客户端要单独测一遍：Lemon.Model 是**客户端那一份**程序集（与服务端同名但不同 DLL），
    /// 组件集合与业务初始化路径都不一样（EntryEvent3_InitClient 挂的 12 个组件）。
    /// 这些不变量错了，几乎所有界面都会以 NRE 的形式炸在别处。
    /// </summary>
    public class ClientEntityTests: ClientTestBase
    {
        [Test]
        public void ClientScene_HasAllBusinessNodes()
        {
            // 与 EntryEvent3_InitClient 对齐：少了任何一个，对应界面打开就 NRE
            Assert.IsNotNull(this.Root.GetNode<PlayerNode>(), "PlayerNode 缺失（UnitHelper 依赖它）");
            Assert.IsNotNull(this.Root.GetNode<CurrentScenesNode>(), "CurrentScenesNode 缺失（场景切换依赖它）");
            Assert.IsNotNull(this.Root.GetNode<AccountInfoNode>());
            Assert.IsNotNull(this.Root.GetNode<ServerInfosNode>());
            Assert.IsNotNull(this.Root.GetNode<RoleInfosNode>());
            Assert.IsNotNull(this.Root.GetNode<AdventureNode>());
            Assert.IsNotNull(this.Root.GetNode<BagNode>());
            Assert.IsNotNull(this.Root.GetNode<ChatNode>());
            Assert.IsNotNull(this.Root.GetNode<EquipmentsNode>());
            Assert.IsNotNull(this.Root.GetNode<ForgeNode>());
            Assert.IsNotNull(this.Root.GetNode<RankNode>());
            Assert.IsNotNull(this.Root.GetNode<TaskNode>());

            // EntryEvent1 挂的框架组件（Timer 被 ForgeNode 的定时器用到）
            Assert.IsNotNull(this.Root.GetNode<TimerNode>(), "EntryEvent1 没跑？ForgeNode 的定时器会 NRE");
            Assert.IsNotNull(this.Root.GetNode<ObjectWait>());
        }

        [Test]
        public void AddChild_AssignsIdAndParent_AndIsRegistered()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();

            Assert.Greater(taskInfo.Id, 0, "AddChild 必须生成 Id");
            Assert.AreSame(this.Root, taskInfo.Parent);
            Assert.AreEqual(1, this.Root.ChildrenCount());
            Assert.IsNotNull(taskInfo.IScene, "挂到树上的 Entity 必须有 IScene");
            Assert.IsFalse(taskInfo.IsDisposed);
            Assert.Greater(taskInfo.InstanceId, 0);
        }

        [Test]
        public void FetchedEntity_IsConsideredDisposedUntilAttached()
        {
            // Entity.IsDisposed 就是 InstanceId == 0；没挂到树上的裸对象一律是"已销毁"，
            // 这也是 EntityRef 拒绝未挂树对象的原因（见下一条用例）。
            TaskInfo bare = ObjectPool.Fetch<TaskInfo>(false);

            Assert.IsNotNull(bare);
            Assert.AreEqual(0, bare.InstanceId);
            Assert.IsTrue(bare.IsDisposed);
        }

        [Test]
        public void EntityRef_ThrowsForUnattachedEntity_AndInvalidatesAfterDispose()
        {
            TaskInfo bare = ObjectPool.Fetch<TaskInfo>(false);
            Assert.Throws<Exception>(() => { EntityRef<TaskInfo> _ = bare; }, "未挂树的 Entity 不该能转成 EntityRef");

            TaskInfo attached = this.Root.AddChild<TaskInfo>();
            EntityRef<TaskInfo> entityRef = attached;
            Assert.AreSame(attached, entityRef.Entity);

            attached.Dispose();

            Assert.IsNull(entityRef.Entity, "Entity 被 Dispose 后 EntityRef 必须失效（返回 null 而不是野引用）");
        }

        [Test]
        public void RemoveChild_DisposesAndRemoves()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();
            long id = taskInfo.Id;

            this.Root.RemoveChild(id);

            Assert.AreEqual(0, this.Root.ChildrenCount());
            Assert.IsTrue(taskInfo.IsDisposed);
            Assert.IsNull(taskInfo.Parent);
        }

        [Test]
        public void AddNode_Duplicate_Throws()
        {
            Assert.IsNotNull(this.Root.GetNode<TaskNode>());

            Exception exception = Assert.Throws<Exception>(() => this.Root.AddNode<TaskNode>());
            Assert.IsTrue(exception.Message.Contains("already has node"), "重复挂组件的报错要能看出是哪个类型：" + exception.Message);
        }

        [Test]
        public void RemoveNode_DisposesNode()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();
            NumericNode numericNode = taskInfo.AddNode<NumericNode>();
            numericNode.SetNoEvent(NumericType.Hp, 100);

            taskInfo.RemoveNode<NumericNode>();

            Assert.IsTrue(numericNode.IsDisposed, "RemoveNode 必须 Dispose 组件");
            Assert.IsNull(taskInfo.GetNode<NumericNode>());
        }

        [Test]
        public void Dispose_DetachesFromParent_AndAllowsReuse()
        {
            Item item = this.Root.GetNode<BagNode>().AddChildWithId<Item, int>(1, 1001);
            Assert.IsFalse(item.IsDisposed);

            item.Dispose();

            Assert.IsTrue(item.IsDisposed);
            Assert.AreEqual(0, item.InstanceId);
            Assert.AreEqual(0, this.Root.GetNode<BagNode>().ChildrenCount(), "Dispose 要从父节点的 Children 里摘掉");
        }

        [Test]
        public void DisposeParent_DisposesChildren()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();
            Item item = bagNode.AddChildWithId<Item, int>(77, 1001);

            this.Root.RemoveNode<BagNode>();

            Assert.IsTrue(item.IsDisposed, "父组件销毁时子节点必须一起销毁");
        }
    }
}
