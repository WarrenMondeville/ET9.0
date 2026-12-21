using System;

namespace ET.Client
{
    [FriendOf(typeof(RoleInfosComponent))]
    public class RoleInfosComponentDestroysystem: DestroySystem<RoleInfosComponent>
    {
        protected override void Destroy(RoleInfosComponent self)
        {
            foreach (EntityRef<RoleInfo> selfRoleInfoRef in self.RoleInfos)
            {
                selfRoleInfoRef.Entity?.Dispose();
            }
            self.RoleInfos.Clear();
            self.CurrentRoleId = 0;
        }
    }
    [FriendOf(typeof(RoleInfosComponent))]
    public static class RoleInfosComponentSystem
    {
        public static void AddRoleInfo(RoleInfosComponent self, RoleInfo info)
        {
            self.RoleInfos.Add(info);
        }
        
        public static void Add(RoleInfosComponent self, RoleInfo info)
        {
            self.RoleInfos.Add(info);
        }

    }
}
