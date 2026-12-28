using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Client
{
    public static partial class UnitFactory
    {
       
         public static Unit Create(Scene currentScene, UnitInfo unitInfo)
        {
	        UnitNode unitNode = currentScene.GetNode<UnitNode>();
	        Unit unit = unitNode.AddChildWithId<Unit, int>(unitInfo.UnitId, unitInfo.ConfigId);
	        unitNode.Add(unit);
	        unit.Position = unitInfo.Position;
	        if (unitInfo.Forward.x != 0 || unitInfo.Forward.y != 0 || unitInfo.Forward.z != 0)
	        {
		        unit.Forward = unitInfo.Forward;
	        }
	        
	        NumericNode numericNode = unit.AddNode<NumericNode>();

	        foreach (var kv in unitInfo.KV)
	        {
		        numericNode.Set(kv.Key, kv.Value);
	        }
	        
	        unit.AddNode<MoveNode>();
	        if (unitInfo.MoveInfo != null && unitInfo.MoveInfo.Points.Count > 0)
	        {
		        unitInfo.MoveInfo.Points[0] = unit.Position;
		        unit.MoveToAsync(unitInfo.MoveInfo.Points).Forget();
	        }

	        unit.AddNode<ObjectWait>();

	        //unit.AddNode<XunLuoPathNode>();
	        EventSystem.Instance.Publish(unit.Scene(), new AfterUnitCreate() {Unit = unit});
            return unit;
        }

        public static Unit CreateMonster(Scene currentScene, int configId)
        {
	        UnitNode unitNode = currentScene.GetNode<UnitNode>();
	        Unit unit = unitNode.AddChildWithId<Unit, int>(IdGenerater.Instance.GenerateId(), configId);
	        unitNode.Add(unit);

	        NumericNode numericNode = unit.AddNode<NumericNode>();
	        numericNode.SetNoEvent(NumericType.IsAlive,1);
	        numericNode.SetNoEvent(NumericType.DamageValue,unit.Config().DamageValue);
	        numericNode.SetNoEvent(NumericType.HPValue,unit.Config().MaxHP);
	        numericNode.SetNoEvent(NumericType.Hp,unit.Config().MaxHP);

	        unit.AddNode<ObjectWait>();
	        //unit.Type = UnitType.Monster;
	        //Game.EventSystem.Publish(new EventType.AfterUnitCreate() { Unit = unit });
	        EventSystem.Instance.Publish(unit.Scene(), new AfterUnitCreate() {Unit = unit});
	        return unit;
        }
    }
}
