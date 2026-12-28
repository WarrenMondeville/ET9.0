using System;
using Lemon;
using Lemon.Tests.Infrastructure;
using TrueSync;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 帧同步内核的纯数据部分：FrameBuffer 环形缓冲、FixedTimeCounter、OneFrameInputs、LSInput。
    /// 这些是回滚/对拍的基础，边界错一位就是运行时荒腔走板（比如快照写到别帧上、hash 取到别人的）。
    /// </summary>
    public class LockStepFrameTests
    {
        public LockStepFrameTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        private static OneFrameInputs InputsOf(params (long PlayerId, float X, float Y)[] values)
        {
            OneFrameInputs inputs = OneFrameInputs.Create();
            foreach ((long playerId, float x, float y) in values)
            {
                inputs.Inputs[playerId] = new LSInput { V = new TSVector2(x, y) };
            }

            return inputs;
        }

        [Fact]
        public void LSConstValue_MatchesDesign()
        {
            // 这些数字直接决定帧率与快照密度；改了就说明是故意调整，需要同步改测试与文档
            Assert.Equal(1, LSConstValue.MatchCount);
            Assert.Equal(50, LSConstValue.UpdateInterval);
            Assert.Equal(20, LSConstValue.FrameCountPerSecond);
            Assert.Equal(1200, LSConstValue.SaveLSWorldFrameCount);
            Assert.Equal(1000 / LSConstValue.UpdateInterval, LSConstValue.FrameCountPerSecond);
            Assert.Equal(60 * LSConstValue.FrameCountPerSecond, LSConstValue.SaveLSWorldFrameCount);
        }

        [Fact]
        public void FrameBuffer_IndexesInputsByModulo()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);

            OneFrameInputs frame1 = frameBuffer.FrameInputs(1);
            OneFrameInputs frame9 = frameBuffer.FrameInputs(9);

            // 9 % 8 == 1，同一格；这是设计（环形复用），断言以防改坏取帧逻辑
            Assert.Same(frame1, frame9);
            Assert.NotSame(frameBuffer.FrameInputs(1), frameBuffer.FrameInputs(2));
        }

        [Fact]
        public void FrameBuffer_HashSetGet_IsPerFrameAndWraps()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);

            // 未写入时是 0
            Assert.Equal(0L, frameBuffer.GetHash(2));

            frameBuffer.SetHash(2, 123);
            Assert.Equal(123L, frameBuffer.GetHash(2));
            Assert.Equal(0L, frameBuffer.GetHash(3));

            // capacity=8，MaxFrame=600，600 % 8 == 0 → 覆盖 frame 0 的槽位
            frameBuffer.SetHash(0, 1);
            frameBuffer.SetHash(600, 2);
            Assert.Equal(2L, frameBuffer.GetHash(0));
            Assert.Equal(2L, frameBuffer.GetHash(600));
        }

        [Fact]
        public void FrameBuffer_SnapshotSetGet()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);

            Assert.NotNull(frameBuffer.Snapshot(0));
            Assert.Empty(frameBuffer.Snapshot(0));

            byte[] bytes = { 1, 2, 3 };
            frameBuffer.SetSnapshot(3, bytes);
            Assert.Same(bytes, frameBuffer.Snapshot(3));
            Assert.Empty(frameBuffer.Snapshot(4));
        }

        [Fact]
        public void FrameBuffer_CheckFrame_Bounds()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);

            Assert.True(frameBuffer.CheckFrame(0));
            Assert.True(frameBuffer.CheckFrame(frameBuffer.MaxFrame));
            Assert.False(frameBuffer.CheckFrame(-1));
            Assert.False(frameBuffer.CheckFrame(frameBuffer.MaxFrame + 1));
        }

        [Fact]
        public void FrameBuffer_OutOfRangeFrame_Throws()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);

            Assert.Throws<Exception>(() => frameBuffer.FrameInputs(-1));
            Assert.Throws<Exception>(() => frameBuffer.FrameInputs(frameBuffer.MaxFrame + 1));
            Assert.Throws<Exception>(() => frameBuffer.GetHash(-1));
            Assert.Throws<Exception>(() => frameBuffer.SetSnapshot(-1, Array.Empty<byte>()));
        }

        [Fact]
        public void FrameBuffer_MoveForward_OnlyNearMaxAndClearsWrappedSlot()
        {
            FrameBuffer frameBuffer = new(frame: 0, capacity: 8);
            Assert.Equal(600, frameBuffer.MaxFrame);

            // 离 MaxFrame 还远：不动
            frameBuffer.MoveForward(0);
            Assert.Equal(600, frameBuffer.MaxFrame);

            // 先在 frame 1 塞输入；601 % 8 == 1，MoveForward 推进后应清掉这一格的旧输入
            frameBuffer.FrameInputs(1).Inputs[7] = new LSInput { V = new TSVector2(1, 0) };
            Assert.Single(frameBuffer.FrameInputs(1).Inputs);

            frameBuffer.MoveForward(580);
            Assert.Equal(601, frameBuffer.MaxFrame);
            Assert.Empty(frameBuffer.FrameInputs(601).Inputs);
        }

        [Fact]
        public void FixedTimeCounter_FrameTime_IsLinear()
        {
            FixedTimeCounter counter = new(startTime: 1000, startFrame: 0, interval: 50);

            Assert.Equal(1000L, counter.FrameTime(0));
            Assert.Equal(1050L, counter.FrameTime(1));
            Assert.Equal(1150L, counter.FrameTime(3));
        }

        [Fact]
        public void FixedTimeCounter_ChangeInterval_KeepsCurrentTime()
        {
            FixedTimeCounter counter = new(startTime: 1000, startFrame: 0, interval: 50);

            // 到第 3 帧时把 interval 改成 40：第 3 帧的绝对时间不能跳变
            counter.ChangeInterval(40, 3);

            Assert.Equal(40, counter.Interval);
            Assert.Equal(1150L, counter.FrameTime(3));
            Assert.Equal(1190L, counter.FrameTime(4));
        }

        [Fact]
        public void FixedTimeCounter_Reset_Rebases()
        {
            FixedTimeCounter counter = new(startTime: 1000, startFrame: 0, interval: 50);
            counter.ChangeInterval(40, 3);
            counter.Reset(2000, 10);

            Assert.Equal(40, counter.Interval); // Reset 只重置时间基准，不动 Interval
            Assert.Equal(2000L, counter.FrameTime(10));
            Assert.Equal(2040L, counter.FrameTime(11));
        }

        [Fact]
        public void OneFrameInputs_Equality_ComparesContent()
        {
            OneFrameInputs a = InputsOf((1, 1, 0), (2, 0, 1));
            OneFrameInputs b = InputsOf((1, 1, 0), (2, 0, 1));
            // 注意：上游的 OneFrameInputs.Equals(object) 比的是 Inputs 字典引用（不是内容），
            // 帧同步代码只用 == / != 运算符，所以这里只断言运算符语义。
            Assert.True(a == b);
            Assert.False(a != b);

            OneFrameInputs differentValue = InputsOf((1, 1, 0), (2, 0, 2));
            Assert.True(a != differentValue);

            OneFrameInputs differentCount = InputsOf((1, 1, 0));
            Assert.True(a != differentCount);

            OneFrameInputs sameCountDifferentId = InputsOf((1, 1, 0), (3, 0, 1));
            Assert.True(a != sameCountDifferentId);
        }

        [Fact]
        public void OneFrameInputs_Equality_NullSafe()
        {
            OneFrameInputs empty = OneFrameInputs.Create();
            OneFrameInputs nullOne = null;
            OneFrameInputs nullTwo = null;

            Assert.True(nullOne == nullTwo);
            Assert.True(nullOne != empty);
            Assert.True(empty != nullOne);
            Assert.False(empty == nullOne);
        }

        [Fact]
        public void OneFrameInputs_CopyTo_ReplacesTargetContent()
        {
            OneFrameInputs from = InputsOf((1, 1, 0));
            OneFrameInputs to = InputsOf((9, 5, 5));

            from.CopyTo(to);

            Assert.True(from == to);
            Assert.Single(to.Inputs);
            Assert.False(to.Inputs.ContainsKey(9));

            // 拷贝后互不影响
            to.Inputs[2] = new LSInput { V = new TSVector2(7, 7) };
            Assert.True(from != to);
        }

        [Fact]
        public void LSInput_EqualityAndHashCode()
        {
            LSInput a = new() { V = new TSVector2(1, 2), Button = 3 };
            LSInput b = new() { V = new TSVector2(1, 2), Button = 3 };

            // 注意：上游的 OneFrameInputs.Equals(object) 比的是 Inputs 字典引用（不是内容），
            // 帧同步代码只用 == / != 运算符，所以这里只断言运算符语义。
            Assert.True(a == b);
            Assert.False(a != b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());

            LSInput differentVector = new() { V = new TSVector2(1, 3), Button = 3 };
            Assert.True(a != differentVector);
            Assert.False(a.Equals(differentVector));

            LSInput differentButton = new() { V = new TSVector2(1, 2), Button = 4 };
            Assert.True(a != differentButton);

            Assert.True(default(LSInput) == default);
        }
    }
}
