using System.Text;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 字符串/编码工具：配置与协议链路里大量使用，容易出现编码回归。
    /// </summary>
    public class StringHelperTests
    {
        [Theory]
        [InlineData("abc", "Abc")]
        [InlineData("A", "A")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void CapitalizeFirstLetter(string input, string expected)
        {
            Assert.Equal(expected, StringHelper.CapitalizeFirstLetter(input));
        }

        [Fact]
        public void ToUtf8_EncodesChineseAsUtf8()
        {
            const string text = "中文abc";

            byte[] utf8 = text.ToUtf8();
            byte[] expected = Encoding.UTF8.GetBytes(text);

            Assert.Equal(expected, utf8);
            Assert.Equal(text, Encoding.UTF8.GetString(utf8));
        }

        [Fact]
        public void HexToBytes_ConvertsPairs()
        {
            Assert.Equal(new byte[] { 0x01, 0xAB, 0xFF }, "01ABFF".HexToBytes());
        }
    }
}
