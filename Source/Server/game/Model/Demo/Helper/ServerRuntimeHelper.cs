using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    public static class ServerRuntimeHelper
    {
        public static async UniTask Disconnect(this Session self)
        {
            if (self == null || self.IsDisposed)
            {
                return;
            }

            long instanceId = self.InstanceId;
            TimerNode timerNode = self.Root().GetNode<TimerNode>();
            if (timerNode != null)
            {
                await timerNode.WaitAsync(1000);
            }

            if (self.IsDisposed || self.InstanceId != instanceId)
            {
                return;
            }

            self.Dispose();
        }

        public static Session FindSession(Scene root, long instanceId)
        {
            if (root == null || instanceId == 0)
            {
                return null;
            }

            NetNode netNode = root.GetNode<NetNode>();
            if (netNode == null)
            {
                return null;
            }

            foreach (Entity entity in netNode.Children.Values)
            {
                if (entity is Session session && session.InstanceId == instanceId)
                {
                    return session;
                }
            }

            return null;
        }
    }
}
