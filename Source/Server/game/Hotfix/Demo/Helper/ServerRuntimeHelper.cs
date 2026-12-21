using System.Collections.Generic;

namespace ET.Server
{
    public static class ServerRuntimeHelper
    {
        public static async ETTask Disconnect(this Session self)
        {
            if (self == null || self.IsDisposed)
            {
                return;
            }

            long instanceId = self.InstanceId;
            TimerComponent timerComponent = self.Root().GetComponent<TimerComponent>();
            if (timerComponent != null)
            {
                await timerComponent.WaitAsync(1000);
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

            NetComponent netComponent = root.GetComponent<NetComponent>();
            if (netComponent == null)
            {
                return null;
            }

            foreach (Entity entity in netComponent.Children.Values)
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
