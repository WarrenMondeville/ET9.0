using Cysharp.Threading.Tasks;
using System;
namespace Lemon.Server
{
    
    public partial class PlayerOfflineOutTimeNode:Entity,IAwake,IDestroy
    {
        public long Timer;

            [Invoke(TimerInvokeType.PlayerOfflineOutTime)]
            public class PlayerOfflineOutTime: ATimer<PlayerOfflineOutTimeNode>
            {
                protected override void Run(PlayerOfflineOutTimeNode self)
                {
                    try
                    {
                        self.KickPlayer();
                    }
                    catch (Exception e)
                    {
                        Log.Error($"playerOffline timer error:{self.Id}\n{e}");
                    }
                }
            }

        public void Destroy()
        {
            this.Root().GetNode<TimerNode>().Remove(ref this.Timer);
        }

        public void Awake()
        {
            this.Timer = this.Root().GetNode<TimerNode>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 10000, TimerInvokeType.PlayerOfflineOutTime,this);
        }

        public void KickPlayer()
        {
            DisconnectHelper.KickPlayer(this.GetParent<Player>()).Forget();
        }


    }
}