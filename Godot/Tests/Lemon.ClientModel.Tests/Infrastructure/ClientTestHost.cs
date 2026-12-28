using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lemon.Client;

namespace Lemon.ClientTests
{
    public static class ClientTestHost
    {
        private const int DefaultTimeoutMs = 60000;
        private static readonly object Sync = new();
        private static readonly List<Fiber> TestFibers = new();
        private static readonly List<Scene> TestScenes = new();
        private static bool initialized;
        private static bool initializing;
        private static int sceneSeq;
        private static bool entryEvent1Published;

        public static ClientTestLog Log => ClientTestLog.Instance;
        public static string[] InitializeErrors { get; private set; } = Array.Empty<string>();
        public static string ProjectRoot { get; private set; }

        public static void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }
            lock (Sync)
            {
                if (initialized || initializing)
                {
                    return;
                }
                initializing = true;
                try
                {
                    Initialize();
                    initialized = true;
                }
                finally
                {
                    initializing = false;
                }
            }
        }

        private static string FindProjectRoot()
        {
            DirectoryInfo dir = new(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "Godot", "global.json")) &&
                    System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "Source")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return Environment.CurrentDirectory;
        }

        private static void Initialize()
        {
            ProjectRoot = FindProjectRoot();
            string originalDir = Environment.CurrentDirectory;
            Environment.CurrentDirectory = ProjectRoot;
            SynchronizationContext originalContext = SynchronizationContext.Current;
            try
            {
                Options options = new()
                {
                    SceneName = "StateSync",
                    StartConfig = "StartConfig/Localhost",
                    Process = 1,
                    Develop = 1,
                    LogLevel = 0,
                    Console = 0,
                };
                World.Instance.AddSingleton(options);
                World.Instance.AddSingleton<Logger>().Log = ClientTestLog.Instance;
                UniTaskScheduler.UnobservedTaskException += e => ClientTestLog.Instance.Error(e);
                World.Instance.AddSingleton<TimeInfo>();
                World.Instance.AddSingleton<FiberManager>();

                Assembly[] assemblies =
                {
                    typeof (World).Assembly,
                    typeof (Entry).Assembly,
                    typeof (ClientTestHost).Assembly,
                };
                World.Instance.AddSingleton<CodeTypes, Assembly[]>(assemblies);
                World.Instance.AddSingleton<SceneTypeSingleton, Type>(typeof (SceneType));
                World.Instance.AddSingleton<ObjectPool>();
                World.Instance.AddSingleton<IdGenerater>();
                World.Instance.AddSingleton<OpcodeType>();
                World.Instance.AddSingleton<MessageQueue>();
                World.Instance.AddSingleton<LogMsg>();

                MongoRegister.Init();
                MemoryPackRegister.Init();
                EntitySerializeRegister.Init();
                CodeTypes.Instance.CodeProcess();

                World.Instance.AddSingleton<ConfigLoader>();
                RunSyncCore(ConfigLoader.Instance.LoadAsync(), 120000);

                InitializeErrors = ClientTestLog.Instance.GetErrors();
                ClientTestLog.Instance.Clear();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(originalContext);
                Environment.CurrentDirectory = originalDir;
            }
        }

        public static Scene CreateClientScene(string name = "TestClientScene", bool withBusinessNodes = true)
        {
            EnsureInitialized();
            Scene scene = CreateRootScene(SceneType.StateSync, name);
            if (!withBusinessNodes)
            {
                return scene;
            }
            scene.AddNode<PlayerNode>();
            scene.AddNode<CurrentScenesNode>();
            scene.AddNode<AccountInfoNode>();
            scene.AddNode<ServerInfosNode>();
            scene.AddNode<RoleInfosNode>();
            scene.AddNode<AdventureNode>();
            scene.AddNode<BagNode>();
            scene.AddNode<ChatNode>();
            scene.AddNode<EquipmentsNode>();
            scene.AddNode<ForgeNode>();
            scene.AddNode<RankNode>();
            scene.AddNode<TaskNode>();
            return scene;
        }

        public static Scene CreateCurrentScene(Scene root, string name = "TestCurrentScene")
        {
            EnsureInitialized();
            CurrentScenesNode currentScenesNode = root.GetNode<CurrentScenesNode>();
            if (currentScenesNode == null)
            {
                throw new InvalidOperationException("root 上没有 CurrentScenesNode，先走 CreateClientScene");
            }
            Scene currentScene = EntitySceneFactory.CreateScene(currentScenesNode,
                IdGenerater.Instance.GenerateId(), IdGenerater.Instance.GenerateInstanceId(), SceneType.Current, name);
            currentScenesNode.Scene = currentScene;
            currentScene.AddNode<UnitNode>();
            TestScenes.Add(currentScene);
            return currentScene;
        }

        public static Unit CreateMyUnit(Scene root, int unitConfigId = 1001)
        {
            Scene currentScene = CurrentScenesNode.CurrentScene(root) ?? CreateCurrentScene(root);
            UnitNode unitNode = currentScene.GetNode<UnitNode>();
            long unitId = IdGenerater.Instance.GenerateId();
            Unit unit = unitNode.AddChildWithId<Unit, int>(unitId, unitConfigId);
            unit.AddNode<NumericNode>();
            root.GetNode<PlayerNode>().MyId = unitId;
            return unit;
        }

        public static void Pump()
        {
            EnsureInitialized();
            PumpCore();
        }

        private static void PumpCore()
        {
            TimeInfo.Instance.Update();
            FiberManager.Instance.Update();
            FiberManager.Instance.LateUpdate();
            Fiber previous = Fiber.Instance;
            try
            {
                foreach (Fiber fiber in TestFibers)
                {
                    if (fiber.IsDisposed)
                    {
                        continue;
                    }
                    Fiber.Instance = fiber;
                    fiber.ThreadSynchronizationContext.Update();
                    fiber.EntitySystem.Update();
                    fiber.EntitySystem.LateUpdate();
                }
            }
            finally
            {
                Fiber.Instance = previous;
            }
        }

        public static void RunSync(UniTask task, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            WaitForCore(() => task.Status != UniTaskStatus.Pending, "UniTask", timeoutMs);
            task.GetAwaiter().GetResult();
        }

        public static T RunSync<T>(UniTask<T> task, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            WaitForCore(() => task.Status != UniTaskStatus.Pending, "UniTask<T>", timeoutMs);
            return task.GetAwaiter().GetResult();
        }

        public static void ClearLog()
        {
            ClientTestLog.Instance.Clear();
        }

        public static void DisposeScenes()
        {
            for (int i = TestScenes.Count - 1; i >= 0; i--)
            {
                Scene scene = TestScenes[i];
                if (scene != null && !scene.IsDisposed)
                {
                    scene.Dispose();
                }
            }
            TestScenes.Clear();
        }

        public static void Shutdown()
        {
            DisposeScenes();
        }

        private static void WaitForCore(Func<bool> condition, string what, int timeoutMs)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (true)
            {
                if (condition())
                {
                    return;
                }
                if (DateTime.UtcNow > deadline)
                {
                    throw new TimeoutException($"等待超时({timeoutMs}ms): {what}");
                }
                PumpCore();
                Thread.Sleep(1);
            }
        }

        private static Scene CreateRootScene(int sceneType, string name)
        {
            ConstructorInfo ctor = typeof (Fiber).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new[] { typeof (int), typeof (int), typeof (int), typeof (string) },
                null);
            if (ctor == null)
            {
                throw new InvalidOperationException("Fiber 的 internal 构造函数签名变了");
            }
            int fiberId = -1 - Interlocked.Increment(ref sceneSeq);
            Fiber fiber = (Fiber)ctor.Invoke(new object[] { fiberId, 0, sceneType, name });
            TestFibers.Add(fiber);
            Scene scene = fiber.Root;
            InitializeSceneNodes(scene);
            TestScenes.Add(scene);
            return scene;
        }

        private static void InitializeSceneNodes(Scene scene)
        {
            if (!entryEvent1Published)
            {
                RunSyncCore(EventSystem.Instance.PublishAsync(scene, new EntryEvent1()), DefaultTimeoutMs);
                entryEvent1Published = true;
                return;
            }
            scene.AddNode<TimerNode>();
            scene.AddNode<CoroutineLockNode>();
            scene.AddNode<ObjectWait>();
            scene.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            scene.AddNode<ProcessInnerSender>();
        }

        private static void RunSyncCore(UniTask task, int timeoutMs)
        {
            WaitForCore(() => task.Status != UniTaskStatus.Pending, "UniTask", timeoutMs);
            task.GetAwaiter().GetResult();
        }
    }
}
