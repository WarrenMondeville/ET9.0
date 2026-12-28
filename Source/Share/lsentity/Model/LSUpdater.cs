using System;
using System.Collections.Generic;

namespace Lemon
{
    /// <summary>
    /// LSWorld 的帧更新队列。按 id 排序后依次调用 ILSUpdate.LSUpdate()，
    /// 新增的实体下一帧才参与更新（避免遍历期间改集合）。
    /// </summary>
    public class LSUpdater: Object
    {
        private List<long> updateIds = new();
        private List<long> newUpdateIds = new();

        private readonly Dictionary<long, EntityRef<LSEntity>> lsEntities = new();

        public void Update()
        {
            if (this.newUpdateIds.Count > 0)
            {
                foreach (long id in this.newUpdateIds)
                {
                    this.updateIds.Add(id);
                }
                this.updateIds.Sort();
                this.newUpdateIds.Clear();
            }

            foreach (long id in this.updateIds)
            {
                LSEntity entity = this.lsEntities[id];
                if (entity == null)
                {
                    this.lsEntities.Remove(id);
                    continue;
                }

                this.newUpdateIds.Add(id);

                try
                {
                    ((ILSUpdate)entity).LSUpdate();
                }
                catch (Exception e)
                {
                    Log.Error($"LSEntity LSUpdate fail: {entity.GetType().FullName} {e}");
                }
            }

            this.updateIds.Clear();
            ObjectHelper.Swap(ref this.updateIds, ref this.newUpdateIds);
        }

        public void Add(LSEntity entity)
        {
            this.newUpdateIds.Add(entity.Id);
            this.lsEntities.TryAdd(entity.Id, entity);
        }
    }
}
