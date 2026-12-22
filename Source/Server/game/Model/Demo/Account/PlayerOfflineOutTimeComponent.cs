using System;
namespace ET.Server
{
    
    [EnableMethod]
    [ComponentOf(typeof(Player))]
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

        private void Destroy()
        {
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
        }

        private void Awake()
        {
            this.Timer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 10000, TimerInvokeType.PlayerOfflineOutTime,this);
        }

        public void KickPlayer()
        {
            DisconnectHelper.KickPlayer(this.GetParent<Player>()).NoContext();
        }

        public class PlayerOfflineOutTimeComponent_DestroySystem: DestroySystem<PlayerOfflineOutTimeComponent>
        {
            protected override void Destroy(PlayerOfflineOutTimeComponent self)
            {
                self.Destroy();
            }
        }

        public class PlayerOfflineOutTimeComponent_AwakeSystem: AwakeSystem<PlayerOfflineOutTimeComponent>
        {
            protected override void Awake(PlayerOfflineOutTimeComponent self)
            {
                self.Awake();
            }
        }
    }
}