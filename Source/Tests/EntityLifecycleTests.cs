using System;
using System.Collections.Generic;
using System.Linq;
using Lemon;
using Lemon.Tests.Infrastructure;
using Unity.Mathematics;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 实体树 / 对象池 / Id 生成。
    ///
    /// 这三样是 Lemon 里所有业务的地基：父子关系错、组件哈希错、对象池复用没清干净，
    /// 报错点会飘到很远的地方（典型是"另一个玩家的数据串到这个人身上"）。
    /// </summary>
    public class EntityLifecycleTests
    {
        public EntityLifecycleTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        [Fact]
        public void CreateScene_HasNodesFromEntryEvent1()
        {
            Scene scene = LemonTestHost.CreateScene();

            Assert.NotEqual(0, scene.Id);
            Assert.True(scene.InstanceId != 0, "Scene 必须注册到 EntitySystem 才有 InstanceId");
            Assert.Equal(SceneType.StateSync, scene.SceneType);

            // EntryEvent1_InitShare 会挂这些；MoveNode/Timer/等待器都依赖它们
            Assert.NotNull(scene.GetNode<TimerNode>());
            Assert.NotNull(scene.GetNode<CoroutineLockNode>());
            Assert.NotNull(scene.GetNode<ObjectWait>());
            Assert.NotNull(scene.GetNode<MailBoxNode>());
            Assert.NotNull(scene.GetNode<ProcessInnerSender>());
        }

        [Fact]
        public void AddNode_ReusesSameInstanceAndIsRemovable()
        {
            Scene scene = LemonTestHost.CreateScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013);

            NumericNode numeric = unit.AddNode<NumericNode>();

            Assert.Same(numeric, unit.GetNode<NumericNode>());
            Assert.Same(numeric, unit.GetNode(typeof (NumericNode)));
            Assert.Equal(1, unit.NodesCount());

            unit.RemoveNode<NumericNode>();
            Assert.Null(unit.GetNode<NumericNode>());
            Assert.Equal(0, unit.NodesCount());
        }

        [Fact]
        public void AddNode_TwiceOnSameEntity_Throws()
        {
            Scene scene = LemonTestHost.CreateScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013);

            unit.AddNode<NumericNode>();

            Exception exception = Assert.ThrowsAny<Exception>(() => unit.AddNode<NumericNode>());
            Assert.Contains("already has node", exception.Message);
        }

        [Fact]
        public void AddChild_ThenDispose_KeepsParentAndChildConsistent()
        {
            Scene scene = LemonTestHost.CreateScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013);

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
        public void DisposeScene_DisposesChildrenAndNodes()
        {
            Scene scene = LemonTestHost.CreateScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013);
            NumericNode numeric = unit.AddNode<NumericNode>();

            scene.Dispose();

            Assert.True(unit.IsDisposed);
            Assert.True(numeric.IsDisposed);
            Assert.Equal(0, unit.ChildrenCount());
        }

        [Fact]
        public void ObjectPool_ReusesDisposedEntity()
        {
            Scene scene = LemonTestHost.CreateScene();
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
            Scene scene = LemonTestHost.CreateScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013, 12.5f, -3.25f);
            NumericNode numeric = unit.AddNode<NumericNode>();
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
            Scene loadedScene = LemonTestHost.CreateScene();
            loadedScene.AddChild(clone);
            Assert.NotEqual(0, clone.InstanceId);
            Assert.Same(clone, loadedScene.GetChild<Unit>(unit.Id));

            // 组件序列化有白名单：只有 ISerializeToEntity / IsSerilizeWithParent 的组件才会写进 BSON，
            // NumericNode 两者都不是，所以读回来是空的（数值由别的路径持久化）。
            Assert.Equal(0, clone.NodesCount());
        }

        [Fact]
        public void Unit_Type_ComesFromConfigTable()
        {
            Scene scene = LemonTestHost.CreateScene();

            Unit player = LemonTestHost.CreateUnit(scene, 1001);
            Unit monster = LemonTestHost.CreateUnit(scene, 1013);

            Assert.Equal(UnitConfigCategory.Instance.Get(1001).Type, player.Type());
            Assert.Equal(UnitConfigCategory.Instance.Get(1013).Type, monster.Type());
        }

        /// <summary>
        /// UnitConfig.Type 与 UnitType 枚举必须一致（1=Player、2=Monster、3=NPC），
        /// AOI 的 SeePlayers/BeSeePlayers 与 MapMessageHelper.Broadcast 依赖该判断。
        /// </summary>
        [Fact]
        public void UnitConfigType_MatchesUnitTypeEnum()
        {
            Assert.Equal(1, UnitConfigCategory.Instance.Get(1001).Type);
            Assert.Equal(UnitType.Player, UnitConfigCategory.Instance.Get(1001).Type);
            Assert.Equal(UnitType.Monster, UnitConfigCategory.Instance.Get(1013).Type);
        }

        [Fact]
        public void EntityLifecycle_ProducesNoErrorLog()
        {
            string[] errors = LemonTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, string.Join("\n", errors.Take(5)));
        }
    }
}
