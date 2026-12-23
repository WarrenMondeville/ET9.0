using System;
using System.Collections.Generic;
using System.Linq;
using ET;
using ET.Tests.Infrastructure;
using Unity.Mathematics;
using Xunit;

namespace ET.Tests
{
    /// <summary>
    /// 实体树 / 对象池 / Id 生成。
    ///
    /// 这三样是 ET 里所有业务的地基：父子关系错、组件哈希错、对象池复用没清干净，
    /// 报错点会飘到很远的地方（典型是"另一个玩家的数据串到这个人身上"）。
    /// </summary>
    public class EntityLifecycleTests
    {
        public EntityLifecycleTests()
        {
            EtTestHost.EnsureInitialized();
            EtTestHost.ClearLog();
        }

        [Fact]
        public void CreateScene_HasComponentsFromEntryEvent1()
        {
            Scene scene = EtTestHost.CreateScene();

            Assert.NotEqual(0, scene.Id);
            Assert.True(scene.InstanceId != 0, "Scene 必须注册到 EntitySystem 才有 InstanceId");
            Assert.Equal(SceneType.StateSync, scene.SceneType);

            // EntryEvent1_InitShare 会挂这些；MoveComponent/Timer/等待器都依赖它们
            Assert.NotNull(scene.GetComponent<TimerComponent>());
            Assert.NotNull(scene.GetComponent<CoroutineLockComponent>());
            Assert.NotNull(scene.GetComponent<ObjectWait>());
            Assert.NotNull(scene.GetComponent<MailBoxComponent>());
            Assert.NotNull(scene.GetComponent<ProcessInnerSender>());
        }

        [Fact]
        public void AddComponent_ReusesSameInstanceAndIsRemovable()
        {
            Scene scene = EtTestHost.CreateScene();
            Unit unit = EtTestHost.CreateUnit(scene, 1013);

            NumericComponent numeric = unit.AddComponent<NumericComponent>();

            Assert.Same(numeric, unit.GetComponent<NumericComponent>());
            Assert.Same(numeric, unit.GetComponent(typeof (NumericComponent)));
            Assert.Equal(1, unit.ComponentsCount());

            unit.RemoveComponent<NumericComponent>();
            Assert.Null(unit.GetComponent<NumericComponent>());
            Assert.Equal(0, unit.ComponentsCount());
        }

        [Fact]
        public void AddComponent_TwiceOnSameEntity_Throws()
        {
            Scene scene = EtTestHost.CreateScene();
            Unit unit = EtTestHost.CreateUnit(scene, 1013);

            unit.AddComponent<NumericComponent>();

            Exception exception = Assert.ThrowsAny<Exception>(() => unit.AddComponent<NumericComponent>());
            Assert.Contains("already has component", exception.Message);
        }

        [Fact]
        public void AddChild_ThenDispose_KeepsParentAndChildConsistent()
        {
            Scene scene = EtTestHost.CreateScene();
            Unit unit = EtTestHost.CreateUnit(scene, 1013);

            Assert.Equal(1, scene.ChildrenCount());
            Assert.Same(unit, scene.GetChild<Unit>(unit.Id));
            Assert.Same(scene, unit.Parent);
            Assert.Same(scene, unit.IScene);

            unit.Dispose();

            Assert.True(unit.IsDisposed);
            Assert.Equal(0, scene.ChildrenCount());
            Assert.Null(scene.GetChild<Unit>(unit.Id));
        }

        [Fact]
        public void DisposeScene_DisposesChildrenAndComponents()
        {
            Scene scene = EtTestHost.CreateScene();
            Unit unit = EtTestHost.CreateUnit(scene, 1013);
            NumericComponent numeric = unit.AddComponent<NumericComponent>();

            scene.Dispose();

            Assert.True(unit.IsDisposed);
            Assert.True(numeric.IsDisposed);
            Assert.Equal(0, unit.ChildrenCount());
        }

        [Fact]
        public void ObjectPool_ReusesDisposedEntity()
        {
            Scene scene = EtTestHost.CreateScene();
            // isFromPool=true 才会走对象池；默认的 AddChild 不复用实例
            Unit first = scene.AddChild<Unit, int>(1013, true);

            first.Dispose();

            Unit second = scene.AddChild<Unit, int>(1013, true);

            Assert.Same(first, second);
            Assert.Equal(1013, second.ConfigId);
            Assert.False(second.IsDisposed);
            Assert.NotEqual(0, second.Id);
            Assert.NotEqual(0, second.InstanceId);
        }

        [Fact]
        public void IdGenerater_GeneratesUniqueIdsCarryingProcess()
        {
            HashSet<long> ids = new();
            const int count = 2000;

            for (int i = 0; i < count; i++)
            {
                long id = IdGenerater.Instance.GenerateId();
                Assert.True(ids.Add(id), $"GenerateId 出现重复: {id}");
            }

            IdStruct idStruct = new(ids.First());
            Assert.Equal(Options.Instance.Process, idStruct.Process);

            HashSet<long> instanceIds = new();
            for (int i = 0; i < count; i++)
            {
                long instanceId = IdGenerater.Instance.GenerateInstanceId();
                Assert.True(instanceIds.Add(instanceId), $"GenerateInstanceId 出现重复: {instanceId}");
            }
        }

        [Fact]
        public void Unit_Position_RoundTripsThroughBson()
        {
            Scene scene = EtTestHost.CreateScene();
            Unit unit = EtTestHost.CreateUnit(scene, 1013, 12.5f, -3.25f);
            NumericComponent numeric = unit.AddComponent<NumericComponent>();
            numeric.Set(NumericType.HpBase, 1234);

            byte[] bytes = MongoHelper.Serialize(unit);
            Assert.True(bytes.Length > 0);

            Unit clone = (Unit) MongoHelper.Deserialize(typeof (Unit), bytes, 0, bytes.Length);

            Assert.Equal(unit.Id, clone.Id);
            Assert.Equal(unit.ConfigId, clone.ConfigId);
            Assert.Equal(12.5f, clone.Position.x, 3);
            Assert.Equal(-3.25f, clone.Position.z, 3);

            // 反序列化出来的实体还没有 IScene，必须挂进场景树才会注册（拿到 InstanceId、挂上组件），
            // 相当于服务端从 DB 读回实体的真实做法。
            // 注意：要挂到"另一个"场景，clone 的 Id 与原 unit 相同（Id 是持久化主键），
            // 挂回同一个场景会因为 Children 主键重复而抛 ArgumentException。
            Scene loadedScene = EtTestHost.CreateScene();
            loadedScene.AddChild(clone);
            Assert.NotEqual(0, clone.InstanceId);
            Assert.Same(clone, loadedScene.GetChild<Unit>(unit.Id));

            // 组件序列化有白名单：只有 ISerializeToEntity / IsSerilizeWithParent 的组件才会写进 BSON，
            // NumericComponent 两者都不是，所以读回来是空的（数值由别的路径持久化）。
            Assert.Equal(0, clone.ComponentsCount());
        }

        [Fact]
        public void Unit_Type_ComesFromConfigTable()
        {
            Scene scene = EtTestHost.CreateScene();

            Unit player = EtTestHost.CreateUnit(scene, 1001);
            Unit monster = EtTestHost.CreateUnit(scene, 1013);

            Assert.Equal(UnitConfigCategory.Instance.Get(1001).Type, player.Type());
            Assert.Equal(UnitConfigCategory.Instance.Get(1013).Type, monster.Type());
        }

        /// <summary>
        /// 现状快照：UnitConfig.Type 存的是 1/2/3，而 UnitType 枚举是包类型编码后的 5001/5002/5003。
        /// AOI 的 SeePlayers/BeSeePlayers 分支靠 UnitType.Player 判断，因此当前配置下玩家分支永远不会命中。
        /// 这条用例变红 = 配置表或枚举改了，请同步核对 AOIHelper/AOIEntity 的玩家分支。
        /// </summary>
        [Fact]
        public void UnitConfigType_DoesNotEqualUnitTypeEnum_IsKnown()
        {
            Assert.Equal(1, UnitConfigCategory.Instance.Get(1001).Type);
            Assert.Equal(UnitType.Player, 5001);
            Assert.NotEqual(UnitType.Player, UnitConfigCategory.Instance.Get(1001).Type);
        }

        [Fact]
        public void EntityLifecycle_ProducesNoErrorLog()
        {
            string[] errors = EtTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, string.Join("\n", errors.Take(5)));
        }
    }
}
