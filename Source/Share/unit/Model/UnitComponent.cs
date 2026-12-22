namespace ET
{
	
	[EnableMethod]
	[ComponentOf(typeof(Scene))]
	public partial class UnitComponent: Entity, IAwake, IDestroy
	{

		private void Awake()
		{
		}

		private void Destroy()
		{
		}

		public void Add(Unit unit)
		{
		}

		public Unit Get(long id)
		{
			Unit unit = this.GetChild<Unit>(id);
			return unit;
		}

		public void Remove(long id)
		{
			Unit unit = this.GetChild<Unit>(id);
			unit?.Dispose();
		}

		public class UnitComponent_AwakeSystem: AwakeSystem<UnitComponent>
		{
		    protected override void Awake(UnitComponent self)
		    {
		        self.Awake();
		    }
		}

		public class UnitComponent_DestroySystem: DestroySystem<UnitComponent>
		{
		    protected override void Destroy(UnitComponent self)
		    {
		        self.Destroy();
		    }
		}

	}
}