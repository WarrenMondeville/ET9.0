using System.Diagnostics;

namespace Lemon
{
    internal sealed class NodesCollectionDebugView    
    {
        private readonly NodesCollection _collection;

        public NodesCollectionDebugView(NodesCollection collection)
        {
            ArgumentNullException.ThrowIfNull(collection);

            _collection = collection;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public Entity[] Items
        {
            get
            {
                Entity[] items = new Entity[_collection.Count];
                _collection.Values.CopyTo(items, 0);
                return items;
            }
        }
    }
    
    [DebuggerTypeProxy(typeof(NodesCollectionDebugView))]
    [DebuggerDisplay("Count = {Count}")]
    public class NodesCollection : SortedDictionary<long, Entity>, IPool
    {
        public static NodesCollection Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<NodesCollection>(isFromPool);
        }
        
        public bool IsFromPool { get; set; }

        public void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }
            
            this.IsFromPool = false;
            this.Clear();
            
            ObjectPool.Recycle(this);
        }
    }
}