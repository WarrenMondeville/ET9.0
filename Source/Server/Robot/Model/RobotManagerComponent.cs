using System.Collections.Generic;

namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class RobotManagerComponent: Entity, IAwake, IDestroy
    {
        public HashSet<int> robots = new();

        private void Awake()
        {
        }

        private void Destroy()
        {
            async ETTask Remove(int f)
            {
                await FiberManager.Instance.Remove(f);
            }

            foreach (int fiberId in this.robots)
            {
                Remove(fiberId).NoContext();
            }
        }

        public async ETTask NewRobot(string account)
        {
            int robot = await FiberManager.Instance.Create(SchedulerType.ThreadPool, this.Zone(), SceneType.Robot, account);
            this.robots.Add(robot);
        }

        public class RobotManagerComponent_AwakeSystem: AwakeSystem<RobotManagerComponent>
        {
            protected override void Awake(RobotManagerComponent self)
            {
                self.Awake();
            }
        }

        public class RobotManagerComponent_DestroySystem: DestroySystem<RobotManagerComponent>
        {
            protected override void Destroy(RobotManagerComponent self)
            {
                self.Destroy();
            }
        }
    }
}