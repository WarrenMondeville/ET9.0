using System;
using System.Collections.Generic;

namespace Lemon
{
    public class ListNode<T>: List<T>, IDisposable
    {
        public ListNode()
        {
        }
        
        public static ListNode<T> Create()
        {
            return ObjectPool.Fetch(typeof (ListNode<T>)) as ListNode<T>;
        }

        public void Dispose()
        {
            if (this.Capacity > 64) // 超过64，让gc回收
            {
                return;
            }
            this.Clear();
            ObjectPool.Recycle(this);
        }
    }
}