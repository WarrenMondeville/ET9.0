using System.Collections.Generic;

namespace ET.Server
{
    public partial class RobotManagerComponent: Entity, IAwake, IDestroy
    {
        public HashSet<int> robots = new();

        public void Awake()
        {
        }

        public void Destroy()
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


    }
}