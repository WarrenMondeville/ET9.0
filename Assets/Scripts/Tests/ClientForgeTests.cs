using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 打造队列（客户端侧）：Production 状态判断 + ForgeComponent 队列维护 + 完成红点联动。
    ///
    /// 时间口径统一用 <c>TimeInfo.Instance.ServerNow()</c>（毫秒），不写死时间戳，
    /// 否则用例会随机器时钟漂移。
    ///
    /// 注意这里有一条**已知缺陷**被钉死在用例里：
    /// <c>ForgeComponent.AddOrUpdateProductionQueue</c> 用 <c>Production.Id</c>（实体 Id）去比
    /// <c>ProductionProto.Id</c>（配置/服务端记录 Id），而 <c>Production.FromMessage</c> 里
    /// <c>self.Id = productionProto.Id</c> 是注释掉的 —— 两者永远不相等，于是"更新队列项"退化成"追加"。
    /// 详见 <see cref="AddOrUpdateProductionQueue_SameProtoId_AppendsInsteadOfUpdating_KnownIssue"/>。
    /// </summary>
    public class ClientForgeTests: ClientTestBase
    {
        private static ProductionProto NewProto(long id, int configId, long startTime, long targetTime, ProductionState state)
        {
            ProductionProto proto = ProductionProto.Create();
            proto.Id = id;
            proto.ConfigId = configId;
            proto.StartTime = startTime;
            proto.TargetTime = targetTime;
            proto.ProductionState = (int) state;
            return proto;
        }

        [Test]
        public void Production_FromMessageAndState()
        {
            Production production = this.Root.AddChild<Production>();
            long now = TimeInfo.Instance.ServerNow();

            production.FromMessage(NewProto(1, 1, now, now + 10000, ProductionState.Making));

            Assert.AreEqual(1, production.ConfigId);
            Assert.IsTrue(production.IsMakingState());
            Assert.IsFalse(production.IsMakingTimeOver(), "还没到目标时间");
        }

        [Test]
        public void Production_IsMakingTimeOver_BoundaryIsTargetTime()
        {
            Production production = this.Root.AddChild<Production>();
            long now = TimeInfo.Instance.ServerNow();

            production.FromMessage(NewProto(1, 1, now - 20000, now - 10000, ProductionState.Making));
            Assert.IsTrue(production.IsMakingTimeOver(), "目标时间已过");

            production.FromMessage(NewProto(1, 1, now, now + 60000, ProductionState.Making));
            Assert.IsFalse(production.IsMakingTimeOver());
        }

        [Test]
        public void Production_GetRemainTimeValue_IsElapsedRatioAndClampedAtOne()
        {
            Production production = this.Root.AddChild<Production>();
            long now = TimeInfo.Instance.ServerNow();

            // 一半时间过去：约 0.5。注意名字叫 RemainTime，算的其实是"已过去比例"，进度条读它。
            production.FromMessage(NewProto(1, 1, now - 5000, now + 5000, ProductionState.Making));
            Assert.That(production.GetRemainTimeValue(), Is.InRange(0.4f, 0.6f));

            // 超时后必须夹到 1，否则进度条会超出
            production.FromMessage(NewProto(1, 1, now - 20000, now - 10000, ProductionState.Making));
            Assert.AreEqual(1f, production.GetRemainTimeValue());
        }

        [Test]
        public void Production_GetRemainTimeValue_BeforeStart_IsNegative_KnownBehavior()
        {
            // 已知行为（未修）：GetRemainTimeValue 只夹上界、不夹下界。
            // 服务端把 StartTime 下发成"未来"时（时钟不同步 / 配置异常）进度条会拿到负值。
            Production production = this.Root.AddChild<Production>();
            long now = TimeInfo.Instance.ServerNow();

            production.FromMessage(NewProto(1, 1, now + 10000, now + 20000, ProductionState.Making));

            Assert.Less(production.GetRemainTimeValue(), 0f,
                    "当前实现不夹下界；若这里变成 0，说明已经修成夹到 0 了，请同步改本用例");
        }

        [Test]
        public void AddOrUpdateProductionQueue_FirstInsert_RegistersProduction()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            ForgeComponent forgeComponent = this.Root.GetComponent<ForgeComponent>();
            long now = TimeInfo.Instance.ServerNow();

            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now, now + 60000, ProductionState.Making));

            Assert.AreEqual(1, forgeComponent.Productions.Count);
            Assert.AreEqual(1, forgeComponent.GetMakingProductionQueueCount());
            Assert.IsFalse(forgeComponent.IsExistMakeQueueOver(), "还在制作中，不该算可领取");
            Assert.AreEqual(1, forgeComponent.ProductionTimedic.Count, "制作中的记录要挂一次性计时器");
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Forge"], "还在制作中，不该亮红点");
            AssertNoErrorLog("首次加入打造队列");
        }

        [Test]
        public void AddOrUpdateProductionQueue_SameProtoId_AppendsInsteadOfUpdating_KnownIssue()
        {
            // 已知缺陷（未修）：GetProductionById 用 Production.Id（实体 Id，IdGenerater 生成）
            // 去比 ProductionProto.Id（服务端记录 Id），而 FromMessage 里 `self.Id = proto.Id` 是注释掉的，
            // 所以永远匹配不上 → 每次下发都 add 一条新的 Production，并各自挂一个计时器。
            //
            // 影响：同一条打造记录被反复下发时（切换界面 / 重连重发）队列会重复堆积，
            // 界面上可能出现多条同样的制作条目，"可领取"判断与计时器也会重复。
            // 修法建议：Production.FromMessage 里补 this.Id = productionProto.Id（并按 Id 建索引）；
            // 或改 GetProductionById 用 ConfigId + 服务端记录 Id 建映射 —— 需服务端/策划确认口径，未改动。
            ClientTestHost.AddRedDot(this.Root);
            ForgeComponent forgeComponent = this.Root.GetComponent<ForgeComponent>();
            long now = TimeInfo.Instance.ServerNow();

            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now, now + 60000, ProductionState.Making));
            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now, now + 60000, ProductionState.Making));

            Assert.AreEqual(2, forgeComponent.Productions.Count, "现状：同一个 proto.Id 会追加成两条（已知缺陷）");
            Assert.AreEqual(2, forgeComponent.ProductionTimedic.Count, "现状：两条记录各自挂一个计时器");
            Assert.AreNotEqual(1L, forgeComponent.GetProductionByIndex(0).Id, "实体 Id 不是 proto.Id，所以查不回去");
        }

        [Test]
        public void AddOrUpdateProductionQueue_OverdueProduction_RaisesForgeRedDot()
        {
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            ForgeComponent forgeComponent = this.Root.GetComponent<ForgeComponent>();
            long now = TimeInfo.Instance.ServerNow();

            // 目标时间已过且仍是 Making = 可领取
            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now - 60000, now - 1000, ProductionState.Making));

            Assert.AreEqual(1, forgeComponent.Productions.Count);
            // 两个判断口径不一样，容易混：
            //   GetMakingProductionQueueCount() 只看 ProductionState（Making 就算，哪怕已经超时）；
            //   IsExistMakeQueueOver()          看的是 Making && 已过目标时间。
            // 界面上"制作中 N"会把可领取的那条也算进去，所以要用 IsExistMakeQueueOver 判红点。
            Assert.AreEqual(1, forgeComponent.GetMakingProductionQueueCount(), "GetMakingProductionQueueCount 只看状态、不看时间");
            Assert.IsTrue(forgeComponent.IsExistMakeQueueOver(), "超时且仍在 Making = 可领取");
            Assert.GreaterOrEqual(redDotComponent.RedDotNodeRetainCount["Forge"], 1, "可领取时 Forge 红点必须亮");
            AssertNoErrorLog("打造完成 → 红点联动");
        }

        [Test]
        public void ProductionQueue_LookupHelpers()
        {
            ClientTestHost.AddRedDot(this.Root);
            ForgeComponent forgeComponent = this.Root.GetComponent<ForgeComponent>();
            long now = TimeInfo.Instance.ServerNow();

            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now, now + 60000, ProductionState.Making));
            forgeComponent.AddOrUpdateProductionQueue(NewProto(2, 2, now, now + 60000, ProductionState.Recived));

            Assert.IsNotNull(forgeComponent.GetProductionByIndex(0));
            Assert.AreEqual(2, forgeComponent.GetProductionByIndex(1).ConfigId);
            Assert.IsNull(forgeComponent.GetProductionByIndex(5), "越界返回 null");
            Assert.IsNull(forgeComponent.GetProductionById(1), "按 proto.Id 查不到（Id 没回填，见已知缺陷用例）");
            Assert.AreEqual(1, forgeComponent.GetMakingProductionQueueCount(), "Recived 状态不算制作中");
        }

        [Test]
        public void ForgeComponent_Destroy_DoesNotReleaseTimers_KnownIssue()
        {
            // 已知问题（未修）：ForgeComponent.Destroy() 是空实现，ProductionTimedic 里的计时器
            // 不会 Remove；Entity.Dispose 会销毁子节点，但 TimerComponent 里的回调还在，
            // 超时后会再发一次 MakeQueueOver（此时组件已经没了，靠事件处理器兜底才不崩）。
            // 这里只钉住现状，避免有人不知情地依赖"Destroy 之后就没有回调了"。
            ClientTestHost.AddRedDot(this.Root);
            ForgeComponent forgeComponent = this.Root.GetComponent<ForgeComponent>();
            long now = TimeInfo.Instance.ServerNow();
            forgeComponent.AddOrUpdateProductionQueue(NewProto(1, 1, now, now + 60000, ProductionState.Making));
            Production production = forgeComponent.GetProductionByIndex(0);
            Assert.IsNotNull(production);
            Assert.AreEqual(1, forgeComponent.ProductionTimedic.Count);

            this.Root.RemoveComponent<ForgeComponent>();

            Assert.IsTrue(production.IsDisposed, "Entity.Dispose 会连带销毁子节点");
            Assert.AreEqual(1, forgeComponent.ProductionTimedic.Count, "Destroy 不清计时器表（现状 / 已知问题）");
        }
    }
}
