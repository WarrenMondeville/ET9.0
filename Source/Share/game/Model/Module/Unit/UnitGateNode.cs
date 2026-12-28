namespace Lemon
{
	public partial class UnitGateNode : Entity, IAwake<long>, ITransfer
	{
		public long GateSessionActorId;

		public void Awake(long a)
		{
		    this.GateSessionActorId = a;
		}


	}
}