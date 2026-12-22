using System;
using System.Collections.Generic;

namespace ET
{
    public class EntitySystem
    {
        private readonly Queue<EntityRef<Entity>> updateQueue = new();
        private readonly Queue<EntityRef<Entity>> lateUpdateQueue = new();

        public virtual void RegisterSystem(Entity component)
        {
            if (component is IUpdate)
            {
                this.updateQueue.Enqueue(component);
            }

            if (component is ILateUpdate)
            {
                this.lateUpdateQueue.Enqueue(component);
            }
        }

        public void Update()
        {
            int count = this.updateQueue.Count;
            while (count-- > 0)
            {
                Entity component = this.updateQueue.Dequeue();
                if (component == null)
                {
                    continue;
                }

                if (component.IsDisposed)
                {
                    continue;
                }

                this.updateQueue.Enqueue(component);

                try
                {
                    ((IUpdate)component).Update();
                }
                catch (Exception e)
                {
                    throw new Exception($"entity system update fail: {component.GetType().FullName}", e);
                }
            }
        }

        public void LateUpdate()
        {
            int count = this.lateUpdateQueue.Count;
            while (count-- > 0)
            {
                Entity component = this.lateUpdateQueue.Dequeue();
                if (component == null)
                {
                    continue;
                }

                if (component.IsDisposed)
                {
                    continue;
                }

                this.lateUpdateQueue.Enqueue(component);

                try
                {
                    ((ILateUpdate)component).LateUpdate();
                }
                catch (Exception e)
                {
                    throw new Exception($"entity system late update fail: {component.GetType().FullName}", e);
                }
            }
        }
    }
}
