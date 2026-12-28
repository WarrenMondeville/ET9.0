using System;
using System.Collections.Generic;

namespace Lemon
{
    public class HashSetNode<T>: HashSet<T>, IDisposable
    {
        public HashSetNode()
        {
        }
        
        public static HashSetNode<T> Create()
        {
            return ObjectPool.Fetch(typeof (HashSetNode<T>)) as HashSetNode<T>;
        }

        public void Dispose()
        {
            this.Clear();
            ObjectPool.Recycle(this);
        }
    }
}