using System;
using System.Collections.Generic;

namespace Lemon
{
    public class EntitySystem
    {
        private readonly Queue<EntityRef<Entity>> updateQueue = new();
        private readonly Queue<EntityRef<Entity>> lateUpdateQueue = new();

        public virtual void RegisterSystem(Entity node)
        {
            if (node is IUpdate)
            {
                this.updateQueue.Enqueue(node);
            }

            if (node is ILateUpdate)
            {
                this.lateUpdateQueue.Enqueue(node);
            }
        }

        public void Update()
        {
            int count = this.updateQueue.Count;
            while (count-- > 0)
            {
                Entity node = this.updateQueue.Dequeue();
                if (node == null)
                {
                    continue;
                }

                if (node.IsDisposed)
                {
                    continue;
                }

                this.updateQueue.Enqueue(node);

                try
                {
                    ((IUpdate)node).Update();
                }
                catch (Exception e)
                {
                    throw new Exception($"entity system update fail: {node.GetType().FullName}", e);
                }
            }
        }

        public void LateUpdate()
        {
            int count = this.lateUpdateQueue.Count;
            while (count-- > 0)
            {
                Entity node = this.lateUpdateQueue.Dequeue();
                if (node == null)
                {
                    continue;
                }

                if (node.IsDisposed)
                {
                    continue;
                }

                this.lateUpdateQueue.Enqueue(node);

                try
                {
                    ((ILateUpdate)node).LateUpdate();
                }
                catch (Exception e)
                {
                    throw new Exception($"entity system late update fail: {node.GetType().FullName}", e);
                }
            }
        }
    }
}
