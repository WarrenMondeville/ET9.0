using System;
namespace ET.Server
{
    
    public partial class PlayerOfflineOutTimeComponent:Entity,IAwake,IDestroy
    {
        public long Timer;

            [Invoke(TimerInvokeType.PlayerOfflineOutTime)]
            public class PlayerOfflineOutTime: ATimer<PlayerOfflineOutTimeComponent>
            {
                protected override void Run(PlayerOfflineOutTimeComponent self)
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
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
        }

        public void Awake()
        {
            this.Timer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 10000, TimerInvokeType.PlayerOfflineOutTime,this);
        }

        public void KickPlayer()
        {
            DisconnectHelper.KickPlayer(this.GetParent<Player>()).NoContext();
        }


    }
}