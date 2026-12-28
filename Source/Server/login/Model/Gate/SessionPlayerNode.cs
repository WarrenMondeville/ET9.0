using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
	public partial class SessionPlayerNode : Entity, IAwake, IDestroy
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

		public void Awake()
		{
		    this.IsLoginAgain = false;
		}

		public void Destroy()
		{
		    if (!this.IsLoginAgain && this.Player != null)
		    {
		        DisconnectHelper.KickPlayer(this.Player).Forget();
		    }

		    this.AccountId = 0;
		    this.PlayerId = 0;
		    this.IsLoginAgain = false;
		}

		public Player GetMyPlayer()
		{
		    return this.Root().GetNode<PlayerNode>().Get(this.AccountId);
		}


	}
}
