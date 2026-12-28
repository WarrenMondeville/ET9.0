using System;
namespace Lemon.Server
{
    public partial class DBManagerNode: Entity, IAwake, IDestroy
    {
        public static DBManagerNode Instance;
        
        public DBNode[] DBNodes { get; set; } = new DBNode[IdGenerater.MaxZone];

        public void Awake()
        {
            DBManagerNode.Instance = this;
        }

        public void Destroy()
        {
            if (DBManagerNode.Instance == this)
            {
                DBManagerNode.Instance = null;
            }
        }

        public DBNode GetZoneDB(int zone)
        {
            DBNode dbNode = this.DBNodes[zone];
            if (dbNode != null)
            {
                return dbNode;
            }

            StartZoneConfig startZoneConfig = StartZoneConfigCategory.Instance.Get(zone);
            if (startZoneConfig.DBConnection == "")
            {
                throw new Exception($"zone: {zone} not found mongo connect string");
            }

            dbNode = this.AddChild<DBNode, string, string, int>(startZoneConfig.DBConnection, startZoneConfig.DBName, zone);
            this.DBNodes[zone] = dbNode;
            return dbNode;
        }


    }
}