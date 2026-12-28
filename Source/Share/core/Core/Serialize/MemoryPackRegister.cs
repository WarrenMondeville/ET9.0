using MemoryPack;

namespace Lemon
{
    public static class MemoryPackRegister
    {
        public static void Init()
        {
            MemoryPackFormatterProvider.Register(new MemoryPackChildrenCollectionFormatter());
            MemoryPackFormatterProvider.Register(new MemoryPackNodesCollectionFormatter());
        }
    }
}