using System.Collections.Generic;
using Unity.Mathematics;

namespace ET.Server
{
    [EnableMethod]
    [FriendOf(typeof(Cell))]
    [ComponentOf(typeof(Unit))]
    public partial class AOIEntity: Entity, IAwake<int, float3>, IDestroy
    {
        public Unit Unit => this.GetParent<Unit>();

        public int ViewDistance;

        private EntityRef<Cell> cell;

        public Cell Cell
        {
            get
            {
                return this.cell;
            }
            set
            {
                this.cell = value;
            }
        }

        // 观察进入视野的Cell
        public HashSet<long> SubEnterCells = new HashSet<long>();

        // 观察离开视野的Cell
        public HashSet<long> SubLeaveCells = new HashSet<long>();
        
        // 观察进入视野的Cell
        public HashSet<long> enterHashSet = new HashSet<long>();

        // 观察离开视野的Cell
        public HashSet<long> leaveHashSet = new HashSet<long>();

        // 我看的见的Unit
        public Dictionary<long, EntityRef<AOIEntity>> SeeUnits = new Dictionary<long, EntityRef<AOIEntity>>();
        
        // 看见我的Unit
        public Dictionary<long, EntityRef<AOIEntity>> BeSeeUnits = new Dictionary<long, EntityRef<AOIEntity>>();
        
        // 我看的见的Player
        public Dictionary<long, EntityRef<AOIEntity>> SeePlayers = new Dictionary<long, EntityRef<AOIEntity>>();

        // 看见我的Player单独放一个Dict，用于广播
        public Dictionary<long, EntityRef<AOIEntity>> BeSeePlayers = new Dictionary<long, EntityRef<AOIEntity>>();

        private void Awake(int distance, float3 pos)
        {
            this.ViewDistance = distance;
            this.Scene().GetComponent<AOIManagerComponent>().Add(this, pos.x, pos.z);
        }

        private void Destroy()
        {
            this.Scene().GetComponent<AOIManagerComponent>()?.Remove(this);
            this.ViewDistance = 0;
            this.SeeUnits.Clear();
            this.SeePlayers.Clear();
            this.BeSeePlayers.Clear();
            this.BeSeeUnits.Clear();
            this.SubEnterCells.Clear();
            this.SubLeaveCells.Clear();
        }

        // 获取在自己视野中的对象
        public Dictionary<long, EntityRef<AOIEntity>> GetSeeUnits()
        {
            return this.SeeUnits;
        }

        public Dictionary<long, EntityRef<AOIEntity>> GetBeSeePlayers()
        {
            return this.BeSeePlayers;
        }

        public Dictionary<long, EntityRef<AOIEntity>> GetSeePlayers()
        {
            return this.SeePlayers;
        }

        // cell中的unit进入self的视野
        public void SubEnter(Cell cell)
        {
            cell.SubsEnterEntities.Add(this.Id, this);
            foreach (KeyValuePair<long, EntityRef<AOIEntity>> kv in cell.AOIUnits)
            {
                if (kv.Key == this.Id)
                {
                    continue;
                }

                this.EnterSight(kv.Value);
            }
        }

        public void UnSubEnter(Cell cell)
        {
            cell.SubsEnterEntities.Remove(this.Id);
        }

        public void SubLeave(Cell cell)
        {
            cell.SubsLeaveEntities.Add(this.Id, this);
        }

        // cell中的unit离开self的视野
        public void UnSubLeave(Cell cell)
        {
            foreach (KeyValuePair<long, EntityRef<AOIEntity>> kv in cell.AOIUnits)
            {
                if (kv.Key == this.Id)
                {
                    continue;
                }

                this.LeaveSight(kv.Value);
            }

            cell.SubsLeaveEntities.Remove(this.Id);
        }

        // enter进入self视野
        public void EnterSight(AOIEntity enter)
        {
            // 有可能之前在Enter，后来出了Enter还在LeaveCell，这样仍然没有删除，继续进来Enter，这种情况不需要处理
            if (this.SeeUnits.ContainsKey(enter.Id))
            {
                return;
            }

            if (!AOISeeCheckHelper.IsCanSee(this, enter))
            {
                return;
            }

            if (this.Unit.Type() == UnitType.Player)
            {
                if (enter.Unit.Type() == UnitType.Player)
                {
                    this.SeeUnits.Add(enter.Id, enter);
                    enter.BeSeeUnits.Add(this.Id, this);
                    this.SeePlayers.Add(enter.Id, enter);
                    enter.BeSeePlayers.Add(this.Id, this);

                }
                else
                {
                    this.SeeUnits.Add(enter.Id, enter);
                    enter.BeSeeUnits.Add(this.Id, this);
                    enter.BeSeePlayers.Add(this.Id, this);
                }
            }
            else
            {
                if (enter.Unit.Type() == UnitType.Player)
                {
                    this.SeeUnits.Add(enter.Id, enter);
                    enter.BeSeeUnits.Add(this.Id, this);
                    this.SeePlayers.Add(enter.Id, enter);
                }
                else
                {
                    this.SeeUnits.Add(enter.Id, enter);
                    enter.BeSeeUnits.Add(this.Id, this);
                }
            }
            EventSystem.Instance.Publish(this.Scene(), new UnitEnterSightRange() { A = this, B = enter });
        }

        // leave离开self视野
        public void LeaveSight(AOIEntity leave)
        {
            if (this.Id == leave.Id)
            {
                return;
            }

            if (!this.SeeUnits.ContainsKey(leave.Id))
            {
                return;
            }

            this.SeeUnits.Remove(leave.Id);
            if (leave.Unit.Type() == UnitType.Player)
            {
                this.SeePlayers.Remove(leave.Id);
            }

            leave.BeSeeUnits.Remove(this.Id);
            if (this.Unit.Type() == UnitType.Player)
            {
                leave.BeSeePlayers.Remove(this.Id);
            }

            EventSystem.Instance.Publish(this.Scene(), new UnitLeaveSightRange { A = this, B = leave });
        }

        /// <summary>
        /// 是否在Unit视野范围内
        /// </summary>
        /// <param name="self"></param>
        /// <param name="unitId"></param>
        /// <returns></returns>
        public bool IsBeSee(long unitId)
        {
            return this.BeSeePlayers.ContainsKey(unitId);
        }

        public class AOIEntity_int_Unity_Mathematics_float3_AwakeSystem: AwakeSystem<AOIEntity, int, Unity.Mathematics.float3>
        {
            protected override void Awake(AOIEntity self, int distance, Unity.Mathematics.float3 pos)
            {
                self.Awake(distance, pos);
            }
        }

        public class AOIEntity_DestroySystem: DestroySystem<AOIEntity>
        {
            protected override void Destroy(AOIEntity self)
            {
                self.Destroy();
            }
        }
    }
}