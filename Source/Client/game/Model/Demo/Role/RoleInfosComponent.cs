using System.Collections.Generic;
using System;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class RoleInfosComponent:Entity,IAwake,IDestroy
    {
        public List<EntityRef<RoleInfo>> RoleInfos = new List<EntityRef<RoleInfo>>();
        public long CurrentRoleId = 0;

        private void Destroy()
        {
            foreach (EntityRef<RoleInfo> selfRoleInfoRef in this.RoleInfos)
            {
                selfRoleInfoRef.Entity?.Dispose();
            }
            this.RoleInfos.Clear();
            this.CurrentRoleId = 0;
        }

        public void AddRoleInfo(RoleInfo info)
        {
            this.RoleInfos.Add(info);
        }

        public void Add(RoleInfo info)
        {
            this.RoleInfos.Add(info);
        }

        public class RoleInfosComponent_DestroySystem: DestroySystem<RoleInfosComponent>
        {
            protected override void Destroy(RoleInfosComponent self)
            {
                self.Destroy();
            }
        }

    }
}
