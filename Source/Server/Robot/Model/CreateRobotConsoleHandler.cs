using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using CommandLine;

namespace Lemon.Server
{
    [ConsoleHandler(ConsoleMode.CreateRobot)]
    public class CreateRobotConsoleHandler: IConsoleHandler
    {
        public async UniTask Run(Fiber fiber, ModeContex contex, string content)
        {
            switch (content)
            {
                case ConsoleMode.CreateRobot:
                {
                    Log.Console("CreateRobot args error!");
                    break;
                }
                default:
                {
                    CreateRobotArgs options = null;
                    Parser.Default.ParseArguments<CreateRobotArgs>(content.Split(' '))
                            .WithNotParsed(error => throw new Exception($"CreateRobotArgs error!"))
                            .WithParsed(o => { options = o; });

                    RobotManagerNode robotManagerNode =
                            fiber.Root.GetNode<RobotManagerNode>() ?? fiber.Root.AddNode<RobotManagerNode>();

                    // 创建机器人
                    TimerNode timerNode = fiber.Root.GetNode<TimerNode>();
                    for (int i = 0; i < options.Num; ++i)
                    {
                        await robotManagerNode.NewRobot($"Robot_{i}");
                        Log.Console($"create robot {i}");
                        await timerNode.WaitAsync(2000);
                    }
                    break;
                }
            }
            contex.Parent.RemoveNode<ModeContex>();
            await UniTask.CompletedTask;
        }
    }
}