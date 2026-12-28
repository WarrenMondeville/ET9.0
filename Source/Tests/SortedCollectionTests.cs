using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// Lemon 自带的 SortedDictionary / SortedSet 常用于配置与实体集合；
    /// 这两条用例覆盖“有序遍历”和“只读遍历”两个最容易回归的行为。
    /// </summary>
    public class SortedCollectionTests
    {
        [Fact]
        public void SortedDictionary_EnumeratesInKeyOrder()
        {
            SortedDictionary<int, string> dict = new()
            {
                { 3, "c" },
                { 1, "a" },
                { 2, "b" },
            };

            Assert.Equal(new[] { 1, 2, 3 }, dict.Keys.ToArray());
            Assert.Equal("b", dict[2]);
            Assert.True(dict.ContainsKey(3));
            Assert.False(dict.ContainsKey(4));
        }

        [Fact]
        public void SortedDictionary_RemoveKeepsOrder()
        {
            SortedDictionary<int, string> dict = new()
            {
                { 5, "e" },
                { 4, "d" },
                { 6, "f" },
            };

            dict.Remove(5);

            Assert.Equal(new[] { 4, 6 }, dict.Keys.ToArray());
            Assert.Equal(2, dict.Count);
        }

        [Fact]
        public void SortedDictionary_ReadOnlyEnumerationIsRepeatable()
        {
            SortedDictionary<string, int> dict = new()
            {
                { "b", 2 },
                { "a", 1 },
            };

            // 多次只读遍历必须稳定（历史 bug：只读遍历会破坏内部迭代状态）
            Assert.Equal(new[] { "a", "b" }, dict.Keys.ToArray());
            Assert.Equal(new[] { "a", "b" }, dict.Keys.ToArray());
            Assert.Equal(3, dict.Values.Sum());
        }
    }
}
