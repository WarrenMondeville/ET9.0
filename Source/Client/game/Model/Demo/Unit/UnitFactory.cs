using Unity.Mathematics;

namespace ET.Client
{
    public static partial class UnitFactory
    {
       
         public static Unit Create(Scene currentScene, UnitInfo unitInfo)
        {
	        UnitComponent unitComponent = currentScene.GetComponent<UnitComponent>();
	        Unit unit = unitComponent.AddChildWithId<Unit, int>(unitInfo.UnitId, unitInfo.ConfigId);
	        unitComponent.Add(unit);
	        //unit.Type = UnitType.Player;
	        //unit.Position = new Vector3(unitInfo.X, unitInfo.Y, unitInfo.Z);
	        //unit.Forward = new Vector3(unitInfo.ForwardX, unitInfo.ForwardY, unitInfo.ForwardZ);
	        
	        NumericComponent numericComponent = unit.AddComponent<NumericComponent>();

	        foreach (var kv in unitInfo.KV)
	        {
		        numericComponent.Set(kv.Key, kv.Value);
	        }
	        
	        /*unit.AddComponent<MoveComponent>();
	        if (unitInfo.MoveInfo != null)
	        {
		        if (unitInfo.MoveInfo.X.Count > 0)
		        {
			        using (ListComponent<Vector3> list = ListComponent<Vector3>.Create())
			        {
				        list.Add(unit.Position);
				        for (int i = 0; i < unitInfo.MoveInfo.X.Count; ++i)
				        {
					        list.Add(new Vector3(unitInfo.MoveInfo.X[i], unitInfo.MoveInfo.Y[i], unitInfo.MoveInfo.Z[i]));
				        }

				        unit.MoveToAsync(list).NoContext();
			        }
		        }
	        }*/

	        unit.AddComponent<ObjectWait>();

	        //unit.AddComponent<XunLuoPathComponent>();
	        EventSystem.Instance.Publish(unit.Scene(), new AfterUnitCreate() {Unit = unit});
            return unit;
        }

        public static Unit CreateMonster(Scene currentScene, int configId)
        {
	        UnitComponent unitComponent = currentScene.GetComponent<UnitComponent>();
	        Unit unit = unitComponent.AddChildWithId<Unit, int>(IdGenerater.Instance.GenerateId(), configId);
	        unitComponent.Add(unit);

	        NumericComponent numericComponent = unit.AddComponent<NumericComponent>();
	        numericComponent.SetNoEvent(NumericType.IsAlive,1);
	        numericComponent.SetNoEvent(NumericType.DamageValue,unit.Config().DamageValue);
	        numericComponent.SetNoEvent(NumericType.HPValue,unit.Config().MaxHP);
	        numericComponent.SetNoEvent(NumericType.Hp,unit.Config().MaxHP);

	        unit.AddComponent<ObjectWait>();
	        //unit.Type = UnitType.Monster;
	        //Game.EventSystem.Publish(new EventType.AfterUnitCreate() { Unit = unit });
	        EventSystem.Instance.Publish(unit.Scene(), new AfterUnitCreate() {Unit = unit});
	        return unit;
        }
    }
}
