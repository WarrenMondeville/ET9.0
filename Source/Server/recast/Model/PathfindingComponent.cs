using System;
using System.Collections.Generic;
using DotRecast.Core;
using DotRecast.Detour;
using DotRecast.Detour.Io;
using System.IO;
using Unity.Mathematics;

namespace ET
{
    /// <summary>
    /// 同一块地图可能有多种寻路数据，玩家可以随时切换，怪物也可能跟玩家的寻路不一样，寻路组件应该挂在Unit上
    /// </summary>
    [EnableMethod]
    [ComponentOf(typeof(Unit))]
    public partial class PathfindingComponent: Entity, IAwake<string>, IDestroy
    {
        public const int MAX_POLYS = 256;
        
        public const int FindRandomNavPosMaxRadius = 15000;  // 随机找寻路点的最大半径
        
        public RcVec3f extents = new(15, 10, 15);
        
        public string Name;
        
        public DtNavMesh navMesh;
        
        public List<long> polys = new(MAX_POLYS);

        public IDtQueryFilter filter;
        
        public List<StraightPathItem> straightPath = new();

        public DtNavMeshQuery query;

        private void Awake(string name)
        {
            this.Name = name;
            byte[] buffer = NavmeshComponent.Instance.Get(name);

            DtMeshSetReader reader = new();
            using MemoryStream ms = new(buffer);
            using BinaryReader br = new(ms);
            this.navMesh = reader.Read32Bit(br, 6); // cpp recast导出来的要用Read32Bit读取，DotRecast导出来的还没试过

            if (this.navMesh == null)
            {
                throw new Exception($"nav load fail: {name}");
            }

            this.filter = new DtQueryDefaultFilter();
            this.query = new DtNavMeshQuery(this.navMesh);
        }

        private void Destroy()
        {
            this.Name = string.Empty;
            this.navMesh = null;
        }

        public void Find(float3 start, float3 target, List<float3> result)
        {
            if (this.navMesh == null)
            {
                Log.Debug("寻路| Find 失败 pathfinding ptr is zero");
                throw new Exception($"pathfinding ptr is zero: {this.Scene().Name}");
            }

            RcVec3f startPos = new(-start.x, start.y, start.z);
            RcVec3f endPos = new(-target.x, target.y, target.z);

            long startRef;
            long endRef;
            RcVec3f startPt;
            RcVec3f endPt;

            this.query.FindNearestPoly(startPos, this.extents, this.filter, out startRef, out startPt, out _);
            this.query.FindNearestPoly(endPos, this.extents, this.filter, out endRef, out endPt, out _);

            this.query.FindPath(startRef, endRef, startPt, endPt, this.filter, ref this.polys, new DtFindPathOption(0, float.MaxValue));

            if (0 >= this.polys.Count)
            {
                return;
            }

            // In case of partial path, make sure the end point is clamped to the last polygon.
            RcVec3f epos = RcVec3f.Of(endPt.x, endPt.y, endPt.z);
            if (this.polys[^1] != endRef)
            {
                DtStatus dtStatus = this.query.ClosestPointOnPoly(this.polys[^1], endPt, out RcVec3f closest, out bool _);
                if (dtStatus.Succeeded())
                {
                    epos = closest;
                }
            }

            this.query.FindStraightPath(startPt, epos, this.polys, ref this.straightPath, PathfindingComponent.MAX_POLYS, DtNavMeshQuery.DT_STRAIGHTPATH_ALL_CROSSINGS);

            for (int i = 0; i < this.straightPath.Count; ++i)
            {
                RcVec3f pos = this.straightPath[i].pos;
                result.Add(new float3(-pos.x, pos.y, pos.z));
            }
        }

        public class PathfindingComponent_string_AwakeSystem: AwakeSystem<PathfindingComponent, string>
        {
            protected override void Awake(PathfindingComponent self, string name)
            {
                self.Awake(name);
            }
        }

        public class PathfindingComponent_DestroySystem: DestroySystem<PathfindingComponent>
        {
            protected override void Destroy(PathfindingComponent self)
            {
                self.Destroy();
            }
        }
    }
}