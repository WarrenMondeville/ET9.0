using System;
using Unity.Mathematics;

namespace Lemon.Server
{
    public static partial class UnitFactory
    {
        public static Unit Create(Scene scene, long id, int unitType)
        {
            UnitNode unitNode = scene.GetNode<UnitNode>();
            switch (unitType)
            {
                case UnitType.Player:
                {
                    Unit unit = unitNode.AddChildWithId<Unit, int>(id, 1001);
                    unit.AddNode<MoveNode>();
                    unit.Position = new float3(-10, 0, -10);
			
                    NumericNode numericNode = unit.AddNode<NumericNode>();
                    numericNode.Set(NumericType.Speed, 6f); // 速度是6米每秒
                    numericNode.Set(NumericType.AOI, 15000); // 视野15米
                    
                    unitNode.Add(unit);
                    // 加入aoi
                    unit.AddNode<AOIEntity, int, float3>(9 * 1000, unit.Position);
                    return unit;
                }
                default:
                    throw new Exception($"not such unit type: {unitType}");
            }
        }
    }
}