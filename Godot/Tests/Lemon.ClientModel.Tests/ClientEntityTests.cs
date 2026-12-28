using System;
using Lemon.Client;
using Xunit;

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
        [Fact]
        public void ClientScene_HasAllBusinessNodes()
        {
            // 与 EntryEvent3_InitClient 对齐：少了任何一个，对应界面打开就 NRE
            Assert.NotNull(this.Root.GetNode<PlayerNode>());
            Assert.NotNull(this.Root.GetNode<CurrentScenesNode>());
            Assert.NotNull(this.Root.GetNode<AccountInfoNode>());
            Assert.NotNull(this.Root.GetNode<ServerInfosNode>());
            Assert.NotNull(this.Root.GetNode<RoleInfosNode>());
            Assert.NotNull(this.Root.GetNode<AdventureNode>());
            Assert.NotNull(this.Root.GetNode<BagNode>());
            Assert.NotNull(this.Root.GetNode<ChatNode>());
            Assert.NotNull(this.Root.GetNode<EquipmentsNode>());
            Assert.NotNull(this.Root.GetNode<ForgeNode>());
            Assert.NotNull(this.Root.GetNode<RankNode>());
            Assert.NotNull(this.Root.GetNode<TaskNode>());

            // EntryEvent1 挂的框架组件（Timer 被 ForgeNode 的定时器用到）
            Assert.NotNull(this.Root.GetNode<TimerNode>());
            Assert.NotNull(this.Root.GetNode<ObjectWait>());
        }

        [Fact]
        public void AddChild_AssignsIdAndParent_AndIsRegistered()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();

            Assert.True(taskInfo.Id > 0, "AddChild 必须生成 Id");
            Assert.Same(this.Root, taskInfo.Parent);
            Assert.Equal(1, this.Root.ChildrenCount());
            Assert.NotNull(taskInfo.IScene);
            Assert.False(taskInfo.IsDisposed);
            Assert.True(taskInfo.InstanceId > 0);
        }

        [Fact]
        public void FetchedEntity_IsConsideredDisposedUntilAttached()
        {
            // Entity.IsDisposed 就是 InstanceId == 0；没挂到树上的裸对象一律是"已销毁"，
            // 这也是 EntityRef 拒绝未挂树对象的原因（见下一条用例）。
            TaskInfo bare = ObjectPool.Fetch<TaskInfo>(false);

            Assert.NotNull(bare);
            Assert.Equal(0, bare.InstanceId);
            Assert.True(bare.IsDisposed);
        }

        [Fact]
        public void EntityRef_ThrowsForUnattachedEntity_AndInvalidatesAfterDispose()
        {
            TaskInfo bare = ObjectPool.Fetch<TaskInfo>(false);
            Assert.Throws<Exception>(() => { EntityRef<TaskInfo> _ = bare; });

            TaskInfo attached = this.Root.AddChild<TaskInfo>();
            EntityRef<TaskInfo> entityRef = attached;
            Assert.Same(attached, entityRef.Entity);

            attached.Dispose();

            Assert.Null(entityRef.Entity);
        }

        [Fact]
        public void RemoveChild_DisposesAndRemoves()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();
            long id = taskInfo.Id;

            this.Root.RemoveChild(id);

            Assert.Equal(0, this.Root.ChildrenCount());
            Assert.True(taskInfo.IsDisposed);
            Assert.Null(taskInfo.Parent);
        }

        [Fact]
        public void AddNode_Duplicate_Throws()
        {
            Assert.NotNull(this.Root.GetNode<TaskNode>());

            Exception exception = Assert.Throws<Exception>(() => this.Root.AddNode<TaskNode>());
            Assert.True(exception.Message.Contains("already has node"), "重复挂组件的报错要能看出是哪个类型：" + exception.Message);
        }

        [Fact]
        public void RemoveNode_DisposesNode()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();
            NumericNode numericNode = taskInfo.AddNode<NumericNode>();
            numericNode.SetNoEvent(NumericType.Hp, 100);

            taskInfo.RemoveNode<NumericNode>();

            Assert.True(numericNode.IsDisposed, "RemoveNode 必须 Dispose 组件");
            Assert.Null(taskInfo.GetNode<NumericNode>());
        }

        [Fact]
        public void Dispose_DetachesFromParent_AndAllowsReuse()
        {
            Item item = this.Root.GetNode<BagNode>().AddChildWithId<Item, int>(1, 1001);
            Assert.False(item.IsDisposed);

            item.Dispose();

            Assert.True(item.IsDisposed);
            Assert.Equal(0, item.InstanceId);
            Assert.Equal(0, this.Root.GetNode<BagNode>().ChildrenCount());
        }

        [Fact]
        public void DisposeParent_DisposesChildren()
        {
            BagNode bagNode = this.Root.GetNode<BagNode>();
            Item item = bagNode.AddChildWithId<Item, int>(77, 1001);

            this.Root.RemoveNode<BagNode>();

            Assert.True(item.IsDisposed, "父组件销毁时子节点必须一起销毁");
        }
    }
}
