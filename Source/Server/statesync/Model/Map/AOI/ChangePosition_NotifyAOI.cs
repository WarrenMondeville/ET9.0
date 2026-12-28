using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Server
{
    [Event(SceneType.Map)]
    public class ChangePosition_NotifyAOI: AEvent<Scene, ChangePosition>
    {
        protected override async UniTask Run(Scene scene, ChangePosition args)
        {
            Unit unit = args.Unit;
            float3 oldPos = args.OldPos;
            int oldCellX = (int) (oldPos.x * 1000) / AOIManagerNode.CellSize;
            int oldCellY = (int) (oldPos.z * 1000) / AOIManagerNode.CellSize;
            int newCellX = (int) (unit.Position.x * 1000) / AOIManagerNode.CellSize;
            int newCellY = (int) (unit.Position.z * 1000) / AOIManagerNode.CellSize;
            if (oldCellX == newCellX && oldCellY == newCellY)
            {
                return;
            }

            AOIEntity aoiEntity = unit.GetNode<AOIEntity>();
            if (aoiEntity == null)
            {
                return;
            }

            unit.Scene().GetNode<AOIManagerNode>().Move(aoiEntity, newCellX, newCellY);
            await UniTask.CompletedTask;
        }
    }
}