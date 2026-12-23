using System.Collections.Generic;
using System.Linq;
using ET;
using ET.Tests.Infrastructure;
using Xunit;

namespace ET.Tests
{
    /// <summary>
    /// 数值系统（NumericComponent + 数值变化事件 + NumericWatcherComponent）。
    ///
    /// 数值是 5 段公式：final = ((base + add) * (100 + pct%) / 100 + finalAdd) * (100 + finalPct%) / 100，
    /// 其中 pct/finalPct 以万分比存储（10000 = 100%）。算错一个括号，战斗数值就整片偏。
    /// </summary>
    public class NumericTests
    {
        /// <summary>记录 NumbericChange 事件，用来断言"发没发事件"。</summary>
        [Event(SceneType.All)]
        public class NumbericChangeRecorder: AEvent<Scene, NumbericChange>
        {
            public static readonly List<NumbericChange> Events = new();

            protected override ETTask Run(Scene scene, NumbericChange args)
            {
                Events.Add(args);
                return ETTask.CompletedTask;
            }
        }

        public NumericTests()
        {
            EtTestHost.EnsureInitialized();
            EtTestHost.ClearLog();
            NumbericChangeRecorder.Events.Clear();
        }

        private static NumericComponent CreateNumeric(out Unit unit)
        {
            Scene scene = EtTestHost.CreateScene();
            unit = EtTestHost.CreateUnit(scene, 1013);
            return unit.AddComponent<NumericComponent>();
        }

        [Fact]
        public void Insert_ComputesFivePartFormula()
        {
            NumericComponent numeric = CreateNumeric(out _);

            // 100 base + 20 add = 120
            numeric.Set(NumericType.MaxHpBase, 100);
            numeric.Set(NumericType.MaxHpAdd, 20);
            Assert.Equal(120, numeric.GetAsLong(NumericType.MaxHp));

            // +50%（万分比 500000）→ 120 * 1.5 = 180
            numeric.Set(NumericType.MaxHpPct, 500000);
            Assert.Equal(180, numeric.GetAsLong(NumericType.MaxHp));

            // +10 finalAdd → 190
            numeric.Set(NumericType.MaxHpFinalAdd, 10);
            Assert.Equal(190, numeric.GetAsLong(NumericType.MaxHp));

            // +100% finalPct（万分比 1000000）→ 380
            numeric.Set(NumericType.MaxHpFinalPct, 1000000);
            Assert.Equal(380, numeric.GetAsLong(NumericType.MaxHp));
        }

        [Fact]
        public void Pct_IsStoredAsTenThousandths()
        {
            NumericComponent numeric = CreateNumeric(out _);

            numeric.Set(NumericType.SpeedBase, 1000);
            numeric.Set(NumericType.Speed, 1.5f);

            Assert.Equal(15000, numeric.GetAsLong(NumericType.Speed));
            Assert.Equal(1.5f, numeric.GetAsFloat(NumericType.Speed), 3);
        }

        [Fact]
        public void SettingSameValue_DoesNotRaiseEvent()
        {
            NumericComponent numeric = CreateNumeric(out _);

            numeric.Set(NumericType.MaxHpBase, 100);
            int countAfterFirst = NumbericChangeRecorder.Events.Count;
            Assert.True(countAfterFirst > 0, "数值变化应该发 NumbericChange 事件");

            numeric.Set(NumericType.MaxHpBase, 100);
            Assert.Equal(countAfterFirst, NumbericChangeRecorder.Events.Count);
        }

        [Fact]
        public void SetNoEvent_DoesNotRaiseEvent()
        {
            NumericComponent numeric = CreateNumeric(out _);

            numeric.SetNoEvent(NumericType.MaxHpBase, 500);

            Assert.Equal(500, numeric.GetAsLong(NumericType.MaxHpBase));
            Assert.Empty(NumbericChangeRecorder.Events);
        }

        [Fact]
        public void Insert_RaisesEventWithOldAndNewValue()
        {
            NumericComponent numeric = CreateNumeric(out Unit unit);

            numeric.Set(NumericType.HpBase, 10);
            numeric.Set(NumericType.HpBase, 25);

            // HpBase(10011) >= NumericType.Max(10000)，所以走的是"分段数值"路径：
            // 事件里的 NumericType 是聚合后的 Hp(1001)，不是 HpBase 本身。
            NumbericChange last = NumbericChangeRecorder.Events.Last(e => e.NumericType == NumericType.Hp);
            Assert.Equal(10, last.Old);
            Assert.Equal(25, last.New);
            Assert.Same(unit, last.Unit);
        }

        [Fact]
        public void UnknownNumericType_DefaultsToZero()
        {
            NumericComponent numeric = CreateNumeric(out _);

            Assert.Equal(0, numeric.GetAsLong(99999));
            Assert.Equal(0, numeric.GetAsInt(99999));
            Assert.Equal(0f, numeric.GetAsFloat(99999), 3);
        }

        [Fact]
        public void NumericWatcherComponent_IsRegisteredAndToleratesUnknownType()
        {
            Assert.NotNull(NumericWatcherComponent.Instance);

            NumericComponent numeric = CreateNumeric(out Unit unit);

            // 没有匹配的 watcher 时必须静默返回，不能抛
            NumericWatcherComponent.Instance.Run(unit, new NumbericChange { Unit = unit, NumericType = 424242, New = 1 });
            Assert.Equal(0, numeric.GetAsLong(424242));
        }
    }
}
