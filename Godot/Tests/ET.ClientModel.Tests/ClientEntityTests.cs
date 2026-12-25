using System;
using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 客户端 ECS 基础行为：客户端组件树的建立、Entity 生命周期、EntityRef 失效语义。
    ///
    /// 为什么客户端要单独测一遍：ET.Model 是**客户端那一份**程序集（与服务端同名但不同 DLL），
    /// 组件集合与业务初始化路径都不一样（EntryEvent3_InitClient 挂的 12 个组件）。
    /// 这些不变量错了，几乎所有界面都会以 NRE 的形式炸在别处。
    /// </summary>
    public class ClientEntityTests: ClientTestBase
    {
        [Test]
        public void ClientScene_HasAllBusinessComponents()
        {
            // 与 EntryEvent3_InitClient 对齐：少了任何一个，对应界面打开就 NRE
            Assert.IsNotNull(this.Root.GetComponent<PlayerComponent>(), "PlayerComponent 缺失（UnitHelper 依赖它）");
            Assert.IsNotNull(this.Root.GetComponent<CurrentScenesComponent>(), "CurrentScenesComponent 缺失（场景切换依赖它）");
            Assert.IsNotNull(this.Root.GetComponent<AccountInfoComponent>());
            Assert.IsNotNull(this.Root.GetComponent<ServerInfosComponent>());
            Assert.IsNotNull(this.Root.GetComponent<RoleInfosComponent>());
            Assert.IsNotNull(this.Root.GetComponent<AdventureComponent>());
            Assert.IsNotNull(this.Root.GetComponent<BagComponent>());
            Assert.IsNotNull(this.Root.GetComponent<ChatComponent>());
            Assert.IsNotNull(this.Root.GetComponent<EquipmentsComponent>());
            Assert.IsNotNull(this.Root.GetComponent<ForgeComponent>());
            Assert.IsNotNull(this.Root.GetComponent<RankComponent>());
            Assert.IsNotNull(this.Root.GetComponent<TaskComponent>());

            // EntryEvent1 挂的框架组件（Timer 被 ForgeComponent 的定时器用到）
            Assert.IsNotNull(this.Root.GetComponent<TimerComponent>(), "EntryEvent1 没跑？ForgeComponent 的定时器会 NRE");
            Assert.IsNotNull(this.Root.GetComponent<ObjectWait>());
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
        public void AddComponent_Duplicate_Throws()
        {
            Assert.IsNotNull(this.Root.GetComponent<TaskComponent>());

            Exception exception = Assert.Throws<Exception>(() => this.Root.AddComponent<TaskComponent>());
            Assert.IsTrue(exception.Message.Contains("already has component"), "重复挂组件的报错要能看出是哪个类型：" + exception.Message);
        }

        [Test]
        public void RemoveComponent_DisposesComponent()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo>();
            NumericComponent numericComponent = taskInfo.AddComponent<NumericComponent>();
            numericComponent.SetNoEvent(NumericType.Hp, 100);

            taskInfo.RemoveComponent<NumericComponent>();

            Assert.IsTrue(numericComponent.IsDisposed, "RemoveComponent 必须 Dispose 组件");
            Assert.IsNull(taskInfo.GetComponent<NumericComponent>());
        }

        [Test]
        public void Dispose_DetachesFromParent_AndAllowsReuse()
        {
            Item item = this.Root.GetComponent<BagComponent>().AddChildWithId<Item, int>(1, 1001);
            Assert.IsFalse(item.IsDisposed);

            item.Dispose();

            Assert.IsTrue(item.IsDisposed);
            Assert.AreEqual(0, item.InstanceId);
            Assert.AreEqual(0, this.Root.GetComponent<BagComponent>().ChildrenCount(), "Dispose 要从父节点的 Children 里摘掉");
        }

        [Test]
        public void DisposeParent_DisposesChildren()
        {
            BagComponent bagComponent = this.Root.GetComponent<BagComponent>();
            Item item = bagComponent.AddChildWithId<Item, int>(77, 1001);

            this.Root.RemoveComponent<BagComponent>();

            Assert.IsTrue(item.IsDisposed, "父组件销毁时子节点必须一起销毁");
        }
    }
}
