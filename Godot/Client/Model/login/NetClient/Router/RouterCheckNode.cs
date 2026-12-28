using Cysharp.Threading.Tasks;
using System.Net;
using System;
namespace Lemon.Client
{
    public partial class RouterCheckNode: Entity, IAwake
    {

        public void Awake()
        {
            this.CheckAsync().Forget();
        }

        private async UniTask CheckAsync()
        {
            Session session = this.GetParent<Session>();
            long instanceId = this.InstanceId;
            Fiber fiber = this.Fiber();
            Scene root = fiber.Root;

            IPEndPoint realAddress = session.RemoteAddress;
            NetNode netNode = root.GetNode<NetNode>();

            while (true)
            {
                if (this.InstanceId != instanceId)
                {
                    return;
                }

                await fiber.Root.GetNode<TimerNode>().WaitAsync(1000);

                if (this.InstanceId != instanceId)
                {
                    return;
                }

                long time = TimeInfo.Instance.ClientFrameTime();

                if (time - session.LastRecvTime < 7 * 1000)
                {
                    continue;
                }

                try
                {
                    long sessionId = session.Id;

                    (uint localConn, uint remoteConn) = session.AService.GetChannelConn(sessionId);


                    Log.Info($"get recvLocalConn start: {root.Id} {realAddress} {localConn} {remoteConn}");

                    (uint recvLocalConn, IPEndPoint routerAddress) = await netNode.GetRouterAddress(realAddress, localConn, remoteConn);
                    if (recvLocalConn == 0)
                    {
                        Log.Error($"get recvLocalConn fail: {root.Id} {routerAddress} {realAddress} {localConn} {remoteConn}");
                        continue;
                    }

                    Log.Info($"get recvLocalConn ok: {root.Id} {routerAddress} {realAddress} {recvLocalConn} {localConn} {remoteConn}");

                    session.LastRecvTime = TimeInfo.Instance.ClientNow();

                    session.AService.ChangeAddress(sessionId, routerAddress);
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
        }


    }
}