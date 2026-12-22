using System.Collections.Generic;
using System;

namespace ET.Client
{
    public partial class RoleInfosComponent:Entity,IDestroy
    {
        public List<EntityRef<RoleInfo>> RoleInfos = new List<EntityRef<RoleInfo>>();
        public long CurrentRoleId = 0;

        public void Destroy()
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


    }
}
