using System;
using System.Collections.Generic;
using Lemon;
using Lemon.Server;
using Lemon.Tests.Infrastructure;
using Unity.Mathematics;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// AOI（九宫格视野）。
    ///
    /// AOI 的 bug 表现形式是"该看见的人看不见 / 走出了视野还在广播"，日志一般不会报，
    /// 所以这里直接断言 SeeUnits / BeSeeUnits / 订阅集合的对称性。
    ///
    /// AOIHelper 用 <c>Unit.Type() == UnitType.Player</c> 决定 leaveR（玩家多订阅一圈），
    /// UnitConfig.Type 与 UnitType 枚举一致（1=Player、2=Monster、3=NPC）；
    /// 下面大多用 1013（Type=2，怪物）验证非玩家分支。
    /// </summary>
    public class AoiTests
    {
        private const int ViewDistance = 10 * 1000; // 1 格

        public AoiTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        private static Scene CreateAoiScene()
        {
            Scene scene = LemonTestHost.CreateScene();
            scene.AddNode<AOIManagerNode>();
            return scene;
        }

        private static AOIEntity AddAoi(Unit unit, float x, float z)
        {
            return unit.AddNode<AOIEntity, int, float3>(ViewDistance, new float3(x, 0, z));
        }

        [Fact]
        public void CellId_EncodesXYAndRoundTrips()
        {
            long cellId = AOIHelper.CreateCellId(3, -7);

            Assert.Equal(3, (int) ((ulong) cellId >> 32));
            Assert.Equal(-7, (int) (cellId & 0xffffffff));
            Assert.Equal("3:-7", Cell.CellIdToString(cellId));
        }

        [Fact]
        public void CalcEnterAndLeaveCell_CoversThreeByThreeAroundUnit()
        {
            Scene scene = CreateAoiScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013); // Type=2，非 Player
            AOIEntity aoi = AddAoi(unit, 0, 0);

            HashSet<long> enterCells = new();
            HashSet<long> leaveCells = new();
            AOIHelper.CalcEnterAndLeaveCell(aoi, 0, 0, enterCells, leaveCells);

            // r = (ViewDistance - 1) / CellSize + 1 = 1 → 3x3
            Assert.Equal(9, enterCells.Count);
            Assert.Equal(9, leaveCells.Count);
            Assert.Contains(AOIHelper.CreateCellId(0, 0), enterCells);
            Assert.DoesNotContain(AOIHelper.CreateCellId(2, 0), enterCells);
        }

        [Fact]
        public void SameCell_TwoUnitsSeeEachOtherSymmetrically()
        {
            Scene scene = CreateAoiScene();
            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 1, 1);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 2, 2);

            AOIEntity aoiA = AddAoi(unitA, 1, 1);
            AOIEntity aoiB = AddAoi(unitB, 2, 2);

            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id), "A 应该看见同格的 B");
            Assert.True(aoiA.BeSeeUnits.ContainsKey(aoiB.Id), "A 也应该被 B 看见（双方互为视野）");
            Assert.True(aoiB.SeeUnits.ContainsKey(aoiA.Id));
            Assert.True(aoiB.BeSeeUnits.ContainsKey(aoiA.Id));

            Assert.Same(aoiB, (AOIEntity) aoiA.Cell.AOIUnits[aoiB.Id]);
            Assert.Same(aoiA, (AOIEntity) aoiB.Cell.AOIUnits[aoiA.Id]);
        }

        [Fact]
        public void MoveToAnotherCell_LeavesOldSightRange()
        {
            Scene scene = CreateAoiScene();
            AOIManagerNode manager = scene.GetNode<AOIManagerNode>();

            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 1, 0);
            AOIEntity aoiA = AddAoi(unitA, 0, 0);
            AOIEntity aoiB = AddAoi(unitB, 1, 0);

            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id));

            // B 走远 5 格
            manager.Move(aoiB, 5, 0);

            Assert.False(aoiA.SeeUnits.ContainsKey(aoiB.Id), "B 走出视野后 A 不应再看见 B");
            Assert.False(aoiA.BeSeeUnits.ContainsKey(aoiB.Id));
            Assert.False(aoiB.SeeUnits.ContainsKey(aoiA.Id));
            Assert.Equal(5, (int) ((ulong) aoiB.Cell.Id >> 32));
        }

        [Fact]
        public void MoveWithinSameCell_DoesNotDropSight()
        {
            Scene scene = CreateAoiScene();
            AOIManagerNode manager = scene.GetNode<AOIManagerNode>();

            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 1, 0);
            AOIEntity aoiA = AddAoi(unitA, 0, 0);
            AOIEntity aoiB = AddAoi(unitB, 1, 0);
            Cell cellBefore = aoiB.Cell;

            manager.Move(aoiB, 0, 0); // 同一个 cell

            Assert.Same(cellBefore, aoiB.Cell);
            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id));
        }

        [Fact]
        public void Dispose_RemovesUnitFromOthersSight()
        {
            Scene scene = CreateAoiScene();
            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 1, 0);

            AOIEntity aoiA = AddAoi(unitA, 0, 0);
            AOIEntity aoiB = AddAoi(unitB, 1, 0);
            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id));

            aoiA.Dispose();

            Assert.False(aoiB.BeSeeUnits.ContainsKey(aoiA.Id), "A 销毁后不该继续留在 B 的 BeSeeUnits");
            Assert.Empty(aoiA.SeeUnits);
            Assert.Empty(aoiA.BeSeeUnits);
        }

        [Fact]
        public void Remove_CleansUpSightBeforeTheLeftoverCheck()
        {
            // AOIManagerNode.Remove 里的 `SeeUnits.Count > 1 / BeSeeUnits.Count > 1` 是用来抓
            // "离开时还有没清干净的视野关系"的断言。实测：UnSubLeave 会先把别人从 SeeUnits 摘掉，
            // 所以正常离开永远不会触发；再加上自己也在集合里（缺陷 AOI-1），这个阈值的含义被削弱。
            // 这里固化"正常离开不报错"的现状，防止以后改成真会漏日志。
            Scene scene = CreateAoiScene();
            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 1, 0);
            AOIEntity aoiA = AddAoi(unitA, 0, 0);
            AOIEntity aoiB = AddAoi(unitB, 1, 0);
            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id), "前置条件：A 应该看得见 B");

            LemonTestHost.ClearLog();
            aoiA.Dispose();

            string[] errors = LemonTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, $"正常离开不应报错，实际: [{string.Join(" | ", errors)}]");
        }

        /// <summary>
        /// 已知缺陷 AOI-1：单位会把自己写进自己的 SeeUnits / BeSeeUnits。
        ///
        /// 原因：AOIManagerNode.Add 里先 SubEnter（把自己写进 selfCell.SubsEnterEntities），
        /// 再遍历 selfCell.SubsEnterEntities 调 e.EnterSight(aoiEntity) —— 此时 e 可能就是 aoiEntity 自己，
        /// 而 AOIEntity.EnterSight 没有 `this.Id == enter.Id` 的判断（LeaveSight 有这一句）。
        ///
        /// 当前可观察影响：集合语义变成"自己 + 别人"，与字段注释（"我看的见的 Unit"）不符；
        /// 目前没有业务遍历 SeeUnits、Broadcast 走 BeSeePlayers，所以暂时没有线上症状。
        /// 但一旦按 AOI-2 修好 Player 判定、让 Broadcast 用上这些集合，自己就会收到自己的消息。
        /// 修法：EnterSight 开头补一行 `if (this.Id == enter.Id) return;`（未改动，等确认）。
        /// </summary>
        [Fact]
        public void KnownIssue_SelfIsInOwnSightSets()
        {
            Scene scene = CreateAoiScene();
            Unit unit = LemonTestHost.CreateUnit(scene, 1013, 0, 0);

            AOIEntity aoi = AddAoi(unit, 0, 0);

            Assert.True(aoi.SeeUnits.ContainsKey(aoi.Id), "当前实现下单位会看见自己（不该这样，见注释）");
            // EnterSight 里 `enter.BeSeeUnits.Add(this.Id, this)` 在 enter == this 时同样把自己写进去
            Assert.True(aoi.BeSeeUnits.ContainsKey(aoi.Id), "BeSeeUnits 里也会有自己的 Id");
            Assert.Single(aoi.SeeUnits);
        }

        [Fact]
        public void MultipleUnitsInView_AreAllTracked()
        {
            Scene scene = CreateAoiScene();
            Unit center = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            AOIEntity aoiCenter = AddAoi(center, 0, 0);

            List<AOIEntity> others = new();
            for (int i = 1; i <= 4; i++)
            {
                Unit unit = LemonTestHost.CreateUnit(scene, 1013, i * 0.1f, 0);
                others.Add(AddAoi(unit, i * 0.1f, 0));
            }

            // 排除自己（已知缺陷 AOI-1）之后，应该正好看见 4 个别人
            List<long> seenOthers = aoiCenter.SeeUnits.Keys.Where(id => id != aoiCenter.Id).ToList();
            Assert.True(others.Count == seenOthers.Count,
                    $"center 看见 {seenOthers.Count} 个别人，期望 {others.Count} 个；"
                    + $"seen=[{string.Join(",", seenOthers)}] "
                    + $"others=[{string.Join(",", others.ConvertAll(o => o.Id))}] center={aoiCenter.Id}");

            foreach (AOIEntity other in others)
            {
                Assert.True(aoiCenter.SeeUnits.ContainsKey(other.Id));
                Assert.True(other.BeSeeUnits.ContainsKey(aoiCenter.Id));
            }
        }

        [Fact]
        public void IsBeSee_OnlyTrueForPlayers()
        {
            Scene scene = CreateAoiScene();
            Unit unitA = LemonTestHost.CreateUnit(scene, 1013, 0, 0);
            Unit unitB = LemonTestHost.CreateUnit(scene, 1013, 1, 0);
            AOIEntity aoiA = AddAoi(unitA, 0, 0);
            AOIEntity aoiB = AddAoi(unitB, 1, 0);

            // 1013 是怪物（Type=2），只有玩家才会填充 BeSeePlayers
            Assert.True(aoiA.SeeUnits.ContainsKey(aoiB.Id));
            Assert.False(aoiA.IsBeSee(aoiB.Id));
        }

        [Fact]
        public void Player_EntersOwnBeSeePlayers_SoBroadcastReachesSelf()
        {
            Scene scene = CreateAoiScene();
            Unit player = LemonTestHost.CreateUnit(scene, 1001, 0, 0); // Type=1 == UnitType.Player
            AOIEntity aoiPlayer = AddAoi(player, 0, 0);

            // MapMessageHelper.Broadcast 遍历 BeSeePlayers，玩家自己必须在内，否则收不到 M2C_PathfindingResult
            Assert.True(aoiPlayer.BeSeePlayers.ContainsKey(aoiPlayer.Id));
            Assert.True(aoiPlayer.SeePlayers.ContainsKey(aoiPlayer.Id));
        }
    }
}
