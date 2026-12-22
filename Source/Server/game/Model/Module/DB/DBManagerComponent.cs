using System;
namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class DBManagerComponent: Entity, IAwake, IDestroy
    {
        [StaticField]
        public static DBManagerComponent Instance;
        
        public DBComponent[] DBComponents { get; set; } = new DBComponent[IdGenerater.MaxZone];

        private void Awake()
        {
            DBManagerComponent.Instance = this;
        }

        private void Destroy()
        {
            if (DBManagerComponent.Instance == this)
            {
                DBManagerComponent.Instance = null;
            }
        }

        public DBComponent GetZoneDB(int zone)
        {
            DBComponent dbComponent = this.DBComponents[zone];
            if (dbComponent != null)
            {
                return dbComponent;
            }

            StartZoneConfig startZoneConfig = StartZoneConfigCategory.Instance.Get(zone);
            if (startZoneConfig.DBConnection == "")
            {
                throw new Exception($"zone: {zone} not found mongo connect string");
            }

            dbComponent = this.AddChild<DBComponent, string, string, int>(startZoneConfig.DBConnection, startZoneConfig.DBName, zone);
            this.DBComponents[zone] = dbComponent;
            return dbComponent;
        }

        public class DBManagerComponent_AwakeSystem: AwakeSystem<DBManagerComponent>
        {
            protected override void Awake(DBManagerComponent self)
            {
                self.Awake();
            }
        }

        public class DBManagerComponent_DestroySystem: DestroySystem<DBManagerComponent>
        {
            protected override void Destroy(DBManagerComponent self)
            {
                self.Destroy();
            }
        }
    }
}