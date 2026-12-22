using MemoryPack;

namespace ET
{
    [MemoryPackable]
    public partial class AA : Entity, IAwake
    {
    }

    [MemoryPackable]
    public partial class BB : Entity, IAwake, ISerializeToEntity
    {
        [MemoryPackInclude]
        public int B { get; set; }
    }

    [MemoryPackable]
    public partial class CC : Entity, IAwake //, ISerializeToEntity
    {
        [MemoryPackInclude]
        public int C { get; set; }
    }
}