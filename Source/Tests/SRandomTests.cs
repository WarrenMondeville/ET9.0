using System;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 战斗/掉落用的确定性随机：同种子必须同序列，否则回放与帧同步会漂移。
    /// </summary>
    public class SRandomTests
    {
        [Fact]
        public void SameSeed_ProducesSameSequence()
        {
            var a = new SRandom(12345);
            var b = new SRandom(12345);

            for (int i = 0; i < 32; ++i)
            {
                Assert.Equal(a.Next(), b.Next());
            }
        }

        [Fact]
        public void DifferentSeed_ProducesDifferentSequence()
        {
            var a = new SRandom(1);
            var b = new SRandom(2);

            // 极低概率前 8 个全相同，出现即说明种子没生效
            bool anyDifferent = false;
            for (int i = 0; i < 8; ++i)
            {
                if (a.Next() != b.Next())
                {
                    anyDifferent = true;
                    break;
                }
            }

            Assert.True(anyDifferent);
        }

        [Fact]
        public void SetRandomSeed_ResetsSequence()
        {
            var random = new SRandom(777);
            uint first = random.Next();

            random.SetRandomSeed(777);

            Assert.Equal(first, random.Next());
        }

        [Fact]
        public void NextMax_StaysInRange()
        {
            var random = new SRandom(42);

            for (int i = 0; i < 200; ++i)
            {
                Assert.InRange(random.Next(10u), 0u, 9u);
                Assert.InRange(random.Next(10), 0, 9);
            }
        }

        [Fact]
        public void Range_StaysInHalfOpenInterval()
        {
            var random = new SRandom(2024);

            for (int i = 0; i < 200; ++i)
            {
                Assert.InRange(random.Range(5u, 10u), 5u, 9u);
                Assert.InRange(random.Range(5, 10), 5, 9);
            }
        }

        [Fact]
        public void Range_MinGreaterThanMax_Throws()
        {
            var random = new SRandom(1);

            Assert.Throws<ArgumentOutOfRangeException>(() => random.Range(10u, 5u));
            Assert.Throws<ArgumentOutOfRangeException>(() => random.Range(10, 5));
        }

        [Fact]
        public void Range_SingleValue_ReturnsThatValue()
        {
            var random = new SRandom(3);

            // max - min == 1 -> 只会得到 min
            for (int i = 0; i < 16; ++i)
            {
                Assert.Equal(7, random.Range(7, 8));
            }
        }
    }
}
