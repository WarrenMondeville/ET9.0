using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 字节读写与哈希：协议序列化、网络包、缓存键都依赖这些，字节序或算法一改就会静默错包。
    /// </summary>
    public class ByteHelperTests
    {
        [Fact]
        public void WriteTo_Int_IsLittleEndian()
        {
            byte[] buffer = new byte[4];

            buffer.WriteTo(0, 0x01020304);

            Assert.Equal(new byte[] { 0x04, 0x03, 0x02, 0x01 }, buffer);
        }

        [Fact]
        public void WriteTo_UInt_RoundTripsViaHex()
        {
            byte[] buffer = new byte[4];

            buffer.WriteTo(0, 0xDEADBEEFu);

            Assert.Equal("EFBEADDE", buffer.ToHex());
        }

        [Fact]
        public void WriteTo_Short_OnlyWritesTwoBytes()
        {
            byte[] buffer = { 0x11, 0x11, 0x11, 0x11 };

            buffer.WriteTo(1, (short) 0x0203);

            Assert.Equal(new byte[] { 0x11, 0x03, 0x02, 0x11 }, buffer);
        }

        [Fact]
        public void ToHex_UsesUpperCasePairs()
        {
            Assert.Equal("00ABFF", new byte[] { 0x00, 0xAB, 0xFF }.ToHex());
            Assert.Equal("ABFF", new byte[] { 0x00, 0xAB, 0xFF }.ToHex(1, 2));
        }

        [Fact]
        public void ToHex_SingleByte_IsTwoChars()
        {
            Assert.Equal("0F", ((byte) 15).ToHex());
        }

        [Fact]
        public void Utf8ToStr_RespectsOffsetAndCount()
        {
            byte[] bytes = "中文abc".ToUtf8();

            Assert.Equal("中文", bytes.Utf8ToStr(0, 6));
            Assert.Equal("abc", bytes.Utf8ToStr(6, 3));
        }

        [Fact]
        public void Hash_SameInput_SameResult()
        {
            byte[] data = { 1, 2, 3, 4, 5 };

            long first = data.Hash(0, data.Length);
            long second = data.Hash(0, data.Length);

            Assert.Equal(first, second);
        }

        [Fact]
        public void Hash_DifferentInput_DifferentResult()
        {
            byte[] a = { 1, 2, 3, 4, 5 };
            byte[] b = { 1, 2, 3, 4, 6 };

            Assert.NotEqual(a.Hash(0, a.Length), b.Hash(0, b.Length));
        }

        [Fact]
        public void Hash_OnlyCoversGivenRange()
        {
            byte[] data = { 9, 9, 1, 2, 3 };

            // 跳过前缀 9 9，与直接用 {1,2,3} 应该一致
            Assert.Equal(new byte[] { 1, 2, 3 }.Hash(0, 3), data.Hash(2, 3));
        }
    }
}
