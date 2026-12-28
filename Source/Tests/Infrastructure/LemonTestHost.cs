using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Tests.Infrastructure
{
    /// <summary>
    /// 服务端 Model 的进程级测试宿主。
    ///
    /// 等价于 <c>Source/Server/App/Program.cs</c> 的 <c>Init.Start()</c> + <c>Entry.StartAsync()</c>，
    /// 刻意去掉了三样东西：
    ///   1. 网络监听（NetServices）——测试不开端口；
    ///   2. NLog 文件日志——CodeTypes 不包含 Lemon.Loader，改用 <see cref="LemonTestLog"/>；
    ///   3. Console 主循环——改由 <see cref="Pump"/> 显式驱动。
    ///
    /// 关键约束（踩过的坑，改这里之前先读）：
    ///   * <c>FiberManager</c> 的 MainThreadScheduler 构造时会把主线程的 <c>SynchronizationContext</c>
    ///     换成 Lemon 的 <c>ThreadSynchronizationContext</c>，而这个上下文只有 <c>FiberManager.Update()</c>
    ///     时才泵。所以 <b>任何 await 之后都不能直接阻塞等待</b>，必须走 <c>RunSync</c> / <c>WaitFor</c>
    ///     （内部会 Pump），否则 <c>await Task.Delay</c>、<c>await Task.WhenAll</c> 永远不会恢复。
    ///   * Lemon 的 World / 单例是进程级静态状态，因此 <c>Lemon.Tests</c> 已关闭 xUnit 并行
    ///     （见 Infrastructure/LemonTestAssembly.cs），不要在本宿主之外再初始化一次 World。
    ///   * 服务端配置加载用相对路径 <c>Config/...</c>（ConstValue.ExcelPackagePath），
    ///     所以初始化时把当前目录切到仓库根。
    /// </summary>
    public static class LemonTestHost
    {
        private const int DefaultTimeoutMs = 30000;

        private static readonly object Sync = new();

        private static readonly List<Fiber> TestFibers = new();

        private static bool initialized;

        private static bool initializing;

        private static int sceneSeq;

        /// <summary>仓库根目录（含 Config/Bytes 的那一层）</summary>
        public static string RepoRoot { get; private set; }

        /// <summary>测试日志（可以断言没有 Error）</summary>
        public static LemonTestLog Log => LemonTestLog.Instance;

        /// <summary>幂等初始化，用例里随便调。</summary>
        public static void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            lock (Sync)
            {
                if (initialized)
                {
                    return;
                }

                // 初始化过程内部会调 RunSync，而 RunSync 也会进 EnsureInitialized；
                // 没有这个闸门就是无限递归（曾让 dotnet test 直接卡死）。
                if (initializing)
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

        private static void Initialize()
        {
            RepoRoot = FindRepoRoot();
            // 服务端 ConfigLoaderInvoker 用的是相对路径 Config/Bytes/s/...
            Directory.SetCurrentDirectory(RepoRoot);

            // FiberManager 的 MainThreadScheduler 构造时会把当前线程的 SynchronizationContext 换成 Lemon 的。
            // 测试宿主跑在 xUnit 的线程池线程上，不还回去会污染 xUnit 自己的异步调度，所以记下原值最后还原。
            SynchronizationContext originalContext = SynchronizationContext.Current;

            // ---- Init.Start() ----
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

            World.Instance.AddSingleton<Logger>().Log = LemonTestLog.Instance;
            UniTaskScheduler.UnobservedTaskException += e => LemonTestLog.Instance.Error(e);

            World.Instance.AddSingleton<TimeInfo>();
            // 注意：这一步会改主线程 SynchronizationContext，之后必须 Pump 才能跑完 await
            World.Instance.AddSingleton<FiberManager>();

            Assembly[] assemblies =
            {
                typeof (World).Assembly, // Lemon.Core
                typeof (Entry).Assembly, // Lemon.Model（服务端）
                typeof (LemonTestHost).Assembly, // 测试程序集：提供 LogInvoker 与事件记录的桩
            };
            World.Instance.AddSingleton<CodeTypes, Assembly[]>(assemblies);

            // ---- Entry.StartAsync() ----
            World.Instance.AddSingleton<SceneTypeSingleton, Type>(typeof (SceneType));
            World.Instance.AddSingleton<ObjectPool>();
            World.Instance.AddSingleton<IdGenerater>();
            World.Instance.AddSingleton<OpcodeType>();
            World.Instance.AddSingleton<MessageQueue>();
            World.Instance.AddSingleton<LogMsg>();

            MongoRegister.Init();
            MemoryPackRegister.Init();
            EntitySerializeRegister.Init();

            // EventSystem / MessageDispatcher 等 [CodeProcess] 单例在这里注册
            CodeTypes.Instance.CodeProcess();

            // ---- 配表 ----
            World.Instance.AddSingleton<ConfigLoader>();
            // 走 Core 版本，绕开 EnsureInitialized（此时 initialized 还是 false）
            RunSyncCore(ConfigLoader.Instance.LoadAsync(), 120000);

            SynchronizationContext.SetSynchronizationContext(originalContext);
        }

        private static string FindRepoRoot()
        {
            DirectoryInfo dir = new(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Config", "Bytes"))
                    && Directory.Exists(Path.Combine(dir.FullName, "Source", "Server")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            throw new InvalidOperationException(
                $"找不到仓库根目录（从 {AppContext.BaseDirectory} 向上没有 Config/Bytes 与 Source/Server）");
        }

        /// <summary>
        /// 单步泵：等价于服务端 <c>Init.Update()</c> + <c>Init.LateUpdate()</c>，
        /// 另外驱动测试自己创建的 Fiber（它们没有挂到调度器上）。
        /// </summary>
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

        /// <summary>同步等待 UniTask 完成（内部 Pump），失败会把真实异常抛出来。</summary>
        public static void RunSync(UniTask task, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            RunSyncCore(task, timeoutMs);
        }

        /// <summary>同步等待 UniTask&lt;T&gt; 完成（内部 Pump）。</summary>
        public static T RunSync<T>(UniTask<T> task, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            return RunSyncCore(task, timeoutMs);
        }

        /// <summary>等待条件成立，期间持续 Pump。</summary>
        public static void WaitFor(Func<bool> condition, string what, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            WaitForCore(condition, what, timeoutMs);
        }

        // 下面三个 Core 版本不碰 EnsureInitialized，供 Initialize 内部使用（否则递归）
        private static void RunSyncCore(UniTask task, int timeoutMs)
        {
            WaitForCore(() => task.Status != UniTaskStatus.Pending, "UniTask", timeoutMs);
            task.GetAwaiter().GetResult();
        }

        private static T RunSyncCore<T>(UniTask<T> task, int timeoutMs)
        {
            WaitForCore(() => task.Status != UniTaskStatus.Pending, "UniTask<T>", timeoutMs);
            return task.GetAwaiter().GetResult();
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

        /// <summary>推进时间让定时器/帧逻辑跑起来，直到条件成立。</summary>
        public static void Advance(Func<bool> condition, string what, int timeoutMs = DefaultTimeoutMs)
        {
            WaitFor(condition, what, timeoutMs);
        }

        /// <summary>
        /// 创建一棵独立的、不挂调度器的 Scene。
        ///
        /// 故意不走 <c>FiberManager.Create</c>：那条路会触发 FiberInit_Main → EntryEvent2，
        /// 按 StartSceneConfig 拉起一整套进程拓扑（本机实测 18 个 fiber、网络、DB），用例就不确定了。
        /// 这里反射调用 Fiber 的 internal 构造，只复刻 FiberInit_Main 里必要的那一步：
        /// 发 EntryEvent1（给 root 挂 TimerNode / CoroutineLockNode / ObjectWait / MailBoxNode /
        /// ProcessInnerSender，并注册 float3 等 BSON 结构体序列化器）。
        /// 不发 EntryEvent2/3——那是拉拓扑和业务初始化的。
        /// </summary>
        public static Scene CreateScene(int sceneType = SceneType.StateSync, string name = "TestScene")
        {
            EnsureInitialized();

            ConstructorInfo ctor = typeof (Fiber).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new[] { typeof (int), typeof (int), typeof (int), typeof (string) },
                null);
            if (ctor == null)
            {
                throw new InvalidOperationException("Fiber 的 internal 构造函数签名变了，请同步更新 LemonTestHost.CreateScene");
            }

            int fiberId = -1 - Interlocked.Increment(ref sceneSeq);
            Fiber fiber = (Fiber) ctor.Invoke(new object[] { fiberId, 0, sceneType, name });
            TestFibers.Add(fiber);

            Scene scene = fiber.Root;
            RunSync(EventSystem.Instance.PublishAsync(scene, new EntryEvent1()));
            return scene;
        }

        /// <summary>在 Scene 下按配置表创建单位并设置坐标。</summary>
        public static Unit CreateUnit(Scene scene, int configId, float x = 0, float z = 0)
        {
            Unit unit = scene.AddChild<Unit, int>(configId);
            unit.Position = new float3(x, 0, z);
            return unit;
        }

        /// <summary>取全部配表原始字节（走生产上的 EventSystem Invoke 路径）。</summary>
        public static Dictionary<Type, byte[]> GetConfigBytes()
        {
            EnsureInitialized();
            return RunSync(EventSystem.Instance.Invoke<ConfigLoader.GetAllConfigBytes, UniTask<Dictionary<Type, byte[]>>>(
                new ConfigLoader.GetAllConfigBytes()));
        }

        /// <summary>清空收集到的错误日志（用例开始时调，避免互相污染）。</summary>
        public static void ClearLog()
        {
            LemonTestLog.Instance.Clear();
        }
    }
}
