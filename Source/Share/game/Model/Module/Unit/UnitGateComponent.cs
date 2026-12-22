namespace ET
{
	public partial class UnitGateComponent : Entity, IAwake<long>, ITransfer
	{
		public long GateSessionActorId;

		public void Awake(long a)
		{
		    this.GateSessionActorId = a;
		}


	}
}