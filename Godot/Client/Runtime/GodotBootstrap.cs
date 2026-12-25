using System;
using System.Reflection;
using Godot;

namespace ET.GodotClient
{
    public partial class GodotBootstrap : Node
    {
        public static GodotBootstrap Instance { get; private set; }

        private bool initialized;
        private bool disposed;
        private ulong smokeStartMs;

        public static void QuitGame(int exitCode = 0)
        {
            Node node = Instance;
            if (node == null || node.GetTree() == null)
            {
                return;
            }
            node.GetTree().Quit(exitCode);
        }

        public override void _Ready()
        {
            Instance = this;
            Define.Init();
            GodotBootConfig.Load(OS.GetCmdlineUserArgs());
            GD.Print($"[Godot] ET bootstrap starting, scene={GodotBootConfig.SceneName}, config={GodotBootConfig.ConfigMode}, smoke={GodotBootConfig.Smoke}");
            this.smokeStartMs = Time.GetTicksMsec();
            this.Initialize();
        }

        private void Initialize()
        {
            try
            {
                Options options = new Options
                {
                    SceneName = GodotBootConfig.SceneName,
                    StartConfig = "StartConfig/Localhost",
                    Process = 1,
                    Develop = 1,
                    LogLevel = GodotBootConfig.LogLevel,
                    Console = 0,
                };
                World.Instance.AddSingleton(options);
                World.Instance.AddSingleton<Logger>().Log = new GodotLogger("Client", 0);
                ETTask.ExceptionHandler += Log.Error;

                World.Instance.AddSingleton<TimeInfo>();
                World.Instance.AddSingleton<FiberManager>();

                Assembly[] assemblies =
                {
                    typeof (World).Assembly,
                    typeof (Entry).Assembly,
                    typeof (GodotBootstrap).Assembly,
                };
                World.Instance.AddSingleton<CodeTypes, Assembly[]>(assemblies);

                ET.Entry.Start();
                this.initialized = true;
            }
            catch (Exception e)
            {
                GD.PrintErr($"[Godot] bootstrap failed: {e}");
                QuitGame(1);
            }
        }

        public override void _Process(double delta)
        {
            if (!this.initialized || this.disposed)
            {
                return;
            }

            if (!string.IsNullOrEmpty(GodotBootConfig.Smoke) && Time.GetTicksMsec() - this.smokeStartMs > 90000)
            {
                GD.PrintErr("[Godot] smoke test timeout");
                QuitGame(2);
                return;
            }

            try
            {
                if (TimeInfo.Instance != null)
                {
                    TimeInfo.Instance.Update();
                }
                if (FiberManager.Instance != null)
                {
                    FiberManager.Instance.Update();
                    FiberManager.Instance.LateUpdate();
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public override void _ExitTree()
        {
            if (this.disposed)
            {
                return;
            }
            this.disposed = true;
            try
            {
                World.Instance.Dispose();
            }
            catch (Exception e)
            {
                GD.PrintErr($"[Godot] dispose world failed: {e}");
            }
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
