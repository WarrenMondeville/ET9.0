using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace ET.Server
{
    public static partial class ConsoleMode
    {
        public const string ReloadDll = "R";
        public const string ReloadConfig = "C";
        public const string ShowMemory = "M";
        public const string Repl = "Repl";
        public const string Debugger = "Debugger";
        public const string CreateRobot = "CreateRobot";
        public const string Robot = "Robot";
    }

    [EnableMethod]
    [FriendOf(typeof(ModeContex))]
    [ComponentOf(typeof(Scene))]
    public partial class ConsoleComponent: Entity, IAwake
    {
        public CancellationTokenSource CancellationTokenSource;

        private void Awake()
        {
            this.Start().NoContext();
        }

        private async ETTask Start()
        {
            this.CancellationTokenSource = new CancellationTokenSource();

            while (true)
            {
                try
                {
                    ModeContex modeContex = this.GetComponent<ModeContex>();
                    string line = await Task.Factory.StartNew(() =>
                    {
                        Console.Write($"{modeContex?.Mode ?? ""}> ");
                        return Console.In.ReadLine();
                    }, this.CancellationTokenSource.Token);

                    line = line.Trim();

                    switch (line)
                    {
                        case "":
                            break;
                        case "exit":
                            this.RemoveComponent<ModeContex>();
                            break;
                        default:
                        {
                            string[] lines = line.Split(" ");
                            string mode = modeContex == null? lines[0] : modeContex.Mode;

                            IConsoleHandler iConsoleHandler = ConsoleDispatcher.Instance.Get(mode);
                            if (modeContex == null)
                            {
                                modeContex = this.AddComponent<ModeContex>();
                                modeContex.Mode = mode;
                            }
                            await iConsoleHandler.Run(this.Fiber(), modeContex, line);
                            break;
                        }
                    }

                }
                catch (Exception e)
                {
                    Log.Console(e.ToString());
                }
            }
        }

        public class ConsoleComponent_AwakeSystem: AwakeSystem<ConsoleComponent>
        {
            protected override void Awake(ConsoleComponent self)
            {
                self.Awake();
            }
        }
    }
}