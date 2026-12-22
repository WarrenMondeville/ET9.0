namespace ET.Server
{
	[EnableMethod]
	[ComponentOf(typeof(Session))]
	public partial class SessionPlayerComponent : Entity, IAwake, IDestroy
	{
		private EntityRef<Player> player;

		public Player Player
		{
			get
			{
				return this.player;
			}
			set
			{
				this.player = value;
			}
		}

		public long PlayerId { get; set; }

		public long AccountId { get; set; }

		public bool IsLoginAgain { get; set; }

		private void Awake()
		{
		    this.IsLoginAgain = false;
		}

		private void Destroy()
		{
		    if (!this.IsLoginAgain && this.Player != null)
		    {
		        DisconnectHelper.KickPlayer(this.Player).NoContext();
		    }

		    this.AccountId = 0;
		    this.PlayerId = 0;
		    this.IsLoginAgain = false;
		}

		public Player GetMyPlayer()
		{
		    return this.Root().GetComponent<PlayerComponent>().Get(this.AccountId);
		}

		public class SessionPlayerComponent_AwakeSystem: AwakeSystem<SessionPlayerComponent>
		{
		    protected override void Awake(SessionPlayerComponent self)
		    {
		        self.Awake();
		    }
		}

		public class SessionPlayerComponent_DestroySystem: DestroySystem<SessionPlayerComponent>
		{
		    protected override void Destroy(SessionPlayerComponent self)
		    {
		        self.Destroy();
		    }
		}
	}
}
