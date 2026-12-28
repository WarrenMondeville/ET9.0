using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace Lemon.Server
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

    public partial class ConsoleNode: Entity, IAwake
    {
        public CancellationTokenSource CancellationTokenSource;

        public void Awake()
        {
            this.Start().Forget();
        }

        private async UniTask Start()
        {
            this.CancellationTokenSource = new CancellationTokenSource();

            while (true)
            {
                try
                {
                    ModeContex modeContex = this.GetNode<ModeContex>();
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
                            this.RemoveNode<ModeContex>();
                            break;
                        default:
                        {
                            string[] lines = line.Split(" ");
                            string mode = modeContex == null? lines[0] : modeContex.Mode;

                            IConsoleHandler iConsoleHandler = ConsoleDispatcher.Instance.Get(mode);
                            if (modeContex == null)
                            {
                                modeContex = this.AddNode<ModeContex>();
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

    }
}