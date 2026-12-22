using System.Collections.Generic;
using System.Text;

namespace ET.Server
{
    [EnableMethod]
    [ChildOf(typeof(AOIManagerComponent))]
    public partial class Cell: Entity, IAwake, IDestroy
    {
        // 处在这个cell的单位
        public Dictionary<long, EntityRef<AOIEntity>> AOIUnits = new Dictionary<long, EntityRef<AOIEntity>>();

        // 订阅了这个Cell的进入事件
        public Dictionary<long, EntityRef<AOIEntity>> SubsEnterEntities = new Dictionary<long, EntityRef<AOIEntity>>();

        // 订阅了这个Cell的退出事件
        public Dictionary<long, EntityRef<AOIEntity>> SubsLeaveEntities = new Dictionary<long, EntityRef<AOIEntity>>();

        public static string CellIdToString(long cellId)
        {
            int y = (int)(cellId & 0xffffffff);
            int x = (int)((ulong)cellId >> 32);
            return $"{x}:{y}";
        }

        public static string CellIdToString(HashSet<long> cellIds)
        {
            StringBuilder sb = new StringBuilder();
            foreach (long cellId in cellIds)
            {
                sb.Append(CellIdToString(cellId));
                sb.Append(",");
            }

            return sb.ToString();
        }

        private void Awake()
        {

        }

        private void Destroy()
        {
            this.AOIUnits.Clear();

            this.SubsEnterEntities.Clear();

            this.SubsLeaveEntities.Clear();
        }

        public void Add(AOIEntity aoiEntity)
        {
            this.AOIUnits.Add(aoiEntity.Id, aoiEntity);
        }

        public void Remove(AOIEntity aoiEntity)
        {
            this.AOIUnits.Remove(aoiEntity.Id);
        }

        public class Cell_AwakeSystem: AwakeSystem<Cell>
        {
            protected override void Awake(Cell self)
            {
                self.Awake();
            }
        }

        public class Cell_DestroySystem: DestroySystem<Cell>
        {
            protected override void Destroy(Cell self)
            {
                self.Destroy();
            }
        }
    }
}