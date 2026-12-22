using System;
namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Session))]
    public partial class PingComponent: Entity, IAwake, IDestroy
    {
        public long Ping { get; set; } //延迟值

        private void Awake()
        {
            this.PingAsync().NoContext();
        }

        private void Destroy()
        {
            this.Ping = default;
        }

        private async ETTask PingAsync()
        {
            Session session = this.GetParent<Session>();
            long instanceId = this.InstanceId;
            Fiber fiber = this.Fiber();

            while (true)
            {
                try
                {
                    await fiber.Root.GetComponent<TimerComponent>().WaitAsync(2000);
                    if (this.InstanceId != instanceId)
                    {
                        return;
                    }
                    long time1 = TimeInfo.Instance.ClientNow();
                    // C2G_Ping不需要调用dispose，Call中会判断，如果用了对象池会自动回收
                    C2G_Ping c2GPing = C2G_Ping.Create(true);
                    // 这里response要用using才能回收到池，默认不回收
                    using G2C_Ping response = await session.Call(c2GPing) as G2C_Ping;

                    if (this.InstanceId != instanceId)
                    {
                        return;
                    }

                    long time2 = TimeInfo.Instance.ClientNow();
                    this.Ping = time2 - time1;

                    TimeInfo.Instance.ServerMinusClientTime = response.Time + (time2 - time1) / 2 - time2;
                }
                catch (RpcException e)
                {
                    // session断开导致ping rpc报错，记录一下即可，不需要打成error
                    Log.Debug($"session disconnect, ping error: {this.Id} {e.Error}");
                    return;
                }
                catch (Exception e)
                {
                    Log.Debug($"ping error: \n{e}");
                }
            }
        }

        public class PingComponent_AwakeSystem: AwakeSystem<PingComponent>
        {
            protected override void Awake(PingComponent self)
            {
                self.Awake();
            }
        }

        public class PingComponent_DestroySystem: DestroySystem<PingComponent>
        {
            protected override void Destroy(PingComponent self)
            {
                self.Destroy();
            }
        }

    }
}