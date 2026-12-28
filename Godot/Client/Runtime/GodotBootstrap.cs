using System;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Godot;

namespace Lemon.Client
{
    public partial class GodotBootstrap : Node
    {
        public static GodotBootstrap Instance { get; private set; }
        public static float FrameDelta { get; private set; } = 1f / 60f;

        public Node GlobalRoot { get; private set; }
        public Node3D SceneRoot { get; private set; }
        public Node3D UnitRoot { get; private set; }
        public CanvasLayer UILayer { get; private set; }
        public Control FixedRoot { get; private set; }
        public Control NormalRoot { get; private set; }
        public Control PopUpRoot { get; private set; }
        public Control OtherRoot { get; private set; }

        private bool initialized;
        private bool disposed;
        private ulong smokeStartMs;
        private static bool skipWorldDispose;

        public static void QuitGame(int exitCode = 0)
        {
            // 直接退出进程：此时不再销毁 World，避免后台 NetClient 正在回包时销毁实体导致日志报错。
            skipWorldDispose = true;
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
            GD.Print($"[Godot] Lemon bootstrap starting, scene={GodotBootConfig.SceneName}, config={GodotBootConfig.ConfigMode}, smoke={GodotBootConfig.Smoke}");
            this.smokeStartMs = Time.GetTicksMsec();
            this.CreateRoots();
            this.Initialize();
        }

        private void CreateRoots()
        {
            this.GlobalRoot = new Node { Name = "Global" };
            this.AddChild(this.GlobalRoot);

            this.SceneRoot = new Node3D { Name = "Scenes" };
            this.GlobalRoot.AddChild(this.SceneRoot);

            this.UnitRoot = new Node3D { Name = "Unit" };
            this.GlobalRoot.AddChild(this.UnitRoot);

            this.UILayer = new CanvasLayer { Name = "UI", Layer = 10 };
            this.GlobalRoot.AddChild(this.UILayer);

            this.FixedRoot = CreateUIRoot("Low");
            this.NormalRoot = CreateUIRoot("Mid");
            this.PopUpRoot = CreateUIRoot("High");
            this.OtherRoot = CreateUIRoot("Other");
            this.UILayer.AddChild(this.FixedRoot);
            this.UILayer.AddChild(this.NormalRoot);
            this.UILayer.AddChild(this.PopUpRoot);
            this.UILayer.AddChild(this.OtherRoot);
        }

        private static Control CreateUIRoot(string name)
        {
            Control root = new Control
            {
                Name = name,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return root;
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
                UniTaskScheduler.UnobservedTaskException += Log.Error;

                World.Instance.AddSingleton<TimeInfo>();
                World.Instance.AddSingleton<FiberManager>();

                Assembly[] assemblies =
                {
                    typeof (World).Assembly,
                    typeof (Entry).Assembly,
                    typeof (GodotBootstrap).Assembly,
                };
                World.Instance.AddSingleton<CodeTypes, Assembly[]>(assemblies);

                Lemon.Entry.Start();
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

            FrameDelta = Mathf.Clamp((float)delta, 0f, 0.1f);
            GodotAssetService.Poll();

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
            if (skipWorldDispose)
            {
                if (Instance == this)
                {
                    Instance = null;
                }
                return;
            }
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
