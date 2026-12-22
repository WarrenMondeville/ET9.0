namespace ET
{
	
	public partial class UnitComponent: Entity, IAwake, IDestroy
	{

		public void Awake()
		{
		}

		public void Destroy()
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



	}
}