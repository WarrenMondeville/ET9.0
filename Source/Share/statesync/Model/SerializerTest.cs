using MemoryPack;

namespace Lemon
{
    [MemoryPackable]
    public partial class AA : Entity
    {
    }

    [MemoryPackable]
    public partial class BB : Entity, ISerializeToEntity
    {
        [MemoryPackInclude]
        public int B { get; set; }
    }

    [MemoryPackable]
    public partial class CC : Entity //, ISerializeToEntity
    {
        [MemoryPackInclude]
        public int C { get; set; }
    }
}