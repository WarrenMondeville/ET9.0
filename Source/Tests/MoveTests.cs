using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Lemon;
using Lemon.Tests.Infrastructure;
using Unity.Mathematics;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 移动组件。
    ///
    /// MoveNode 的插值靠"帧定时器 + 真实时间"驱动，是服务端少数真正跨帧的异步逻辑，
    /// 光读代码看不出"会不会永远到不了终点"，所以这里用测试宿主把 Fiber 的 Update 泵起来跑真实移动。
    /// </summary>
    public class MoveTests
    {
        public MoveTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        private static MoveNode CreateMove(out Unit unit, out Scene scene)
        {
            scene = LemonTestHost.CreateScene();
            unit = LemonTestHost.CreateUnit(scene, 1013);
            return unit.AddNode<MoveNode>();
        }

        [Fact]
        public void Awake_ResetsState()
        {
            MoveNode move = CreateMove(out _, out _);

            Assert.True(move.IsArrived());
            Assert.Empty(move.Targets);
            Assert.Equal(0f, move.Speed);
            Assert.Equal(0, move.StartTime);
            Assert.Equal(0, move.NeedTime);
            Assert.Equal(0, move.MoveTimer);
        }

        [Fact]
        public void ChangeSpeed_RejectsNonPositiveSpeed()
        {
            MoveNode move = CreateMove(out _, out _);

            Assert.False(move.ChangeSpeed(0f));
            Assert.False(move.ChangeSpeed(-1f));
            Assert.False(move.ChangeSpeed(0.00001f));
        }

        [Fact]
        public void FlashTo_MovesUnitImmediatelyWithoutTimer()
        {
            MoveNode move = CreateMove(out Unit unit, out _);

            Assert.True(move.FlashTo(new float3(3, 0, 4)));

            Assert.Equal(3f, unit.Position.x, 3);
            Assert.Equal(4f, unit.Position.z, 3);
            Assert.True(move.IsArrived(), "FlashTo 不应该留下移动目标");
            Assert.Equal(0, move.MoveTimer);
        }

        [Fact]
        public void MoveToAsync_ReachesTargetAndReturnsTrue()
        {
            MoveNode move = CreateMove(out Unit unit, out _);

            List<float3> path = new() { unit.Position, new float3(1, 0, 0) };

            bool arrived = LemonTestHost.RunSync(move.MoveToAsync(path, 1f, turnTime: 0), timeoutMs: 8000);

            Assert.True(arrived, "移动协程应该以 true 结束");
            Assert.Equal(1f, unit.Position.x, 2);
            Assert.Equal(0f, unit.Position.z, 2);
            Assert.True(move.IsArrived());
            Assert.Equal(0, move.MoveTimer);
        }

        [Fact]
        public void Stop_InterruptsMoveAndReturnsFalse()
        {
            MoveNode move = CreateMove(out Unit unit, out _);

            List<float3> path = new() { unit.Position, new float3(10, 0, 0) };

            UniTask<bool> moving = move.MoveToAsync(path, 0.5f, turnTime: 0);

            // 让它先跑几帧，确保真的在移动
            LemonTestHost.WaitFor(() => !move.IsArrived(), "移动协程启动", 2000);
            LemonTestHost.Pump();

            move.Stop(false);

            Assert.True(move.IsArrived(), "Stop 之后不应该还有移动目标");
            Assert.Equal(0, move.MoveTimer);
            Assert.True(unit.Position.x > -0.001f);
            Assert.True(unit.Position.x < 10f, "中断时不应该瞬移到终点");

            // MoveToAsync 里 await 的 tcs 会被 MoveFinish(false) 结束
            LemonTestHost.RunSync(moving, timeoutMs: 3000);
        }

        [Fact]
        public void MoveToAsync_WithMultiplePoints_WalksThroughThem()
        {
            MoveNode move = CreateMove(out Unit unit, out _);

            List<float3> path = new()
            {
                unit.Position,
                new float3(0.5f, 0, 0),
                new float3(0.5f, 0, 0.5f),
            };

            bool arrived = LemonTestHost.RunSync(move.MoveToAsync(path, 2f, turnTime: 0), timeoutMs: 8000);

            Assert.True(arrived);
            Assert.Equal(0.5f, unit.Position.x, 2);
            Assert.Equal(0.5f, unit.Position.z, 2);
        }

        [Fact]
        public void MoveProducedNoErrorLog()
        {
            string[] errors = LemonTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, string.Join("\n", errors.Take(5)));
        }
    }
}
