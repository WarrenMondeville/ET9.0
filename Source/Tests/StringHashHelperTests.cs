using System;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 字符串哈希（bkdr）：用于分线/分服取模与缓存键，算法或种子一改就会把玩家分到别处。
    /// </summary>
    public class StringHashHelperTests
    {
        [Fact]
        public void GetLongHashCode_PinsAlgorithm()
        {
            // 钉住 bkdr(seed=1313) 的实际输出：算法或种子被改过时会立刻红
            Assert.Equal(288290872906278L, StringHashHelper.GetLongHashCode("abc"));
            Assert.Equal(288290872906279L, StringHashHelper.GetLongHashCode("abd"));
            Assert.Equal(102459L, StringHashHelper.GetLongHashCode("中"));
            Assert.Equal(132748L, StringHashHelper.GetLongHashCode("文"));
        }

        [Fact]
        public void GetLongHashCode_DiffersOnChinese()
        {
            Assert.NotEqual(StringHashHelper.GetLongHashCode("中"), StringHashHelper.GetLongHashCode("文"));
        }

        [Fact]
        public void Mode_StaysInRange()
        {
            for (int mode = 1; mode <= 33; ++mode)
            {
                int value = "player_10086".Mode(mode);
                Assert.InRange(value, 0, mode - 1);
            }
        }

        [Fact]
        public void Mode_IsStableForSameKey()
        {
            Assert.Equal("guild_7".Mode(16), "guild_7".Mode(16));
        }

        [Fact]
        public void Mode_NonPositiveMode_Throws()
        {
            Assert.Throws<Exception>(() => "x".Mode(0));
            Assert.Throws<Exception>(() => "x".Mode(-1));
        }
    }
}
