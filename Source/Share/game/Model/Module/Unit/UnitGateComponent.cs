namespace ET
{
	[EnableMethod]
	[ComponentOf(typeof(Unit))]
	public partial class UnitGateComponent : Entity, IAwake<long>, ITransfer
	{
		public long GateSessionActorId;

		private void Awake(long a)
		{
		    this.GateSessionActorId = a;
		}

		public class UnitGateComponent_long_AwakeSystem: AwakeSystem<UnitGateComponent, long>
		{
		    protected override void Awake(UnitGateComponent self, long a)
		    {
		        self.Awake(a);
		    }
		}

	}
}