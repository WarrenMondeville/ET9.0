using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    public partial class RobotManagerNode: Entity, IAwake, IDestroy
    {
        public HashSet<int> robots = new();

        public void Awake()
        {
        }

        public void Destroy()
        {
            async UniTask Remove(int f)
            {
                await FiberManager.Instance.Remove(f);
            }

            foreach (int fiberId in this.robots)
            {
                Remove(fiberId).Forget();
            }
        }

        public async UniTask NewRobot(string account)
        {
            int robot = await FiberManager.Instance.Create(SchedulerType.ThreadPool, this.Zone(), SceneType.Robot, account);
            this.robots.Add(robot);
        }


    }
}