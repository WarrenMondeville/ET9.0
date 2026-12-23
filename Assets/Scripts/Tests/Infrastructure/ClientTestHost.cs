using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using ET.Client;
using UnityEngine;

namespace ET.ClientTests
{
    /// <summary>
    /// 客户端（ET.Model + ET.View）的进程内测试宿主。
    ///
    /// 等价于 <c>Assets/Scripts/Loader/Init.cs</c> + <c>CodeLoader</c> 的裁剪版：
    ///   1. 注册 World 单例（Options / Logger / TimeInfo / FiberManager / CodeTypes / ObjectPool ...）；
    ///   2. 加载真实配表：Editor 下客户端 <c>GetAllConfigBytes</c> 走 <c>File.ReadAllBytes("Assets/Res/excel/...")</c>，
    ///      <c>GlobalConfig.CodeMode = Client</c>，所以读的是 <c>Bytes/c</c>（不是服务端的 <c>Bytes/s</c>）；
    ///   3. 反射构造 Fiber 并只发 EntryEvent1，得到一个可用的 Scene
    ///      （与服务端 <c>Source/Tests/Infrastructure/EtTestHost.cs</c> 同一手法）。
    ///
    /// 刻意不做（做了就会把 YooAsset / 网络 / UI 拉进来，用例就不可重复了）：
    ///   * 不调 <c>Init.StartAsync</c>（会建 ResourcesComponent、起 YooAsset Package）；
    ///   * 不发 EntryEvent2 / EntryEvent3（会按 StartSceneConfig 拉进程拓扑、走登录流程）；
    ///   * 不挂 <c>GlobalComponent</c>：它的 Awake 直接 <c>GameObject.Find("/Global").transform</c>，
    ///     还要求 <c>/Global/UI/{Mid,High,Low}</c> 层级与 YooAsset Handle，业务逻辑测试不需要；
    ///   * CodeTypes 里不含 ET.Loader：否则 <c>LogInvoker_Unity</c> 与本宿主的
    ///     <c>ClientTestLogInvoker</c> 撞同一个 Invoke key，EventSystem 直接抛 duplicate。
    ///
    /// 三个必须知道的坑（改这个文件前先读）：
    ///   1. 客户端 Editor 版 ET.Core 带 <c>ENABLE_VIEW &amp;&amp; UNITY_EDITOR</c>：
    ///      每个 Entity 注册时会 <c>new GameObject</c> 并挂到 <c>Global/Scenes</c> 下。
    ///      场景里没有这棵层级就 NRE，所以 <see cref="EnsureViewRoot"/> 在初始化时先建出来。
    ///   2. <c>FiberManager</c> 构造时会把当前线程的 <c>SynchronizationContext</c> 换成 ET 自己的，
    ///      而这个上下文只有 <c>FiberManager.Update()</c> 时才泵。所以<b>任何 await 之后都不能直接阻塞等待</b>，
    ///      必须走 <see cref="RunSync"/> / <see cref="WaitFor"/>（内部会 Pump），否则 ETTask 永远不恢复。
    ///   3. ET 的 World / 单例是进程级静态状态，所以整个测试程序集是串行执行的
    ///      （见 Infrastructure/ClientTestAssembly.cs），不要在这里之外再初始化一次 World。
    /// </summary>
    public static class ClientTestHost
    {
        private const int DefaultTimeoutMs = 60000;

        private static readonly object Sync = new();

        /// <summary>本宿主创建的 Fiber。故意不 Dispose：ET 的 Fiber 释放会连带清 EntitySystem，用处不大而坑多。</summary>
        private static readonly List<Fiber> TestFibers = new();

        /// <summary>本宿主创建的 Scene（Order 为创建顺序），用例结束统一 Dispose。</summary>
        private static readonly List<Scene> TestScenes = new();

        private static bool initialized;

        private static bool initializing;

        private static int sceneSeq;

        private static GameObject createdGlobalRoot;

        private static bool entryEvent1Published;

        /// <summary>测试日志（可断言"没有产生 Error"）。</summary>
        public static ClientTestLog Log => ClientTestLog.Instance;

        /// <summary>初始化时 Unity 工程的当前目录（应等于仓库根）。</summary>
        public static string ProjectRoot { get; private set; }

        /// <summary>
        /// 宿主初始化期间产生的 Error 快照（配表加载、OpcodeType 扫协议、EventSystem 注册）。
        /// 用例的 SetUp 会 ClearLog，所以这里留一份，方便断言"启动阶段本身是干净的"。
        /// </summary>
        public static string[] InitializeErrors { get; private set; } = Array.Empty<string>();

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

                // 初始化内部也会调 RunSync（RunSync 又会进 EnsureInitialized），
                // 没有这个闸门就是无限递归。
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
            ProjectRoot = System.IO.Directory.GetCurrentDirectory();

            // 客户端配表加载用的是相对路径（ConstValue.ExcelPackagePath = "Assets/Res/excel"），
            // Unity 编辑器下当前目录本来就是工程根，这里只做校验，不改工作目录（免得影响编辑器自身）。
            if (!System.IO.File.Exists(System.IO.Path.Combine(ProjectRoot, "Assets/Res/excel/Config/Bytes/c/UnitConfigCategory.bytes")))
            {
                throw new InvalidOperationException(
                        $"当前目录不是 Unity 工程根（{ProjectRoot}）：找不到 Assets/Res/excel/Config/Bytes/c/UnitConfigCategory.bytes");
            }

            // FiberManager 会改主线程的 SynchronizationContext；测试跑在 Unity 主线程上，
            // 不还回去会影响后续编辑器行为。
            SynchronizationContext originalContext = SynchronizationContext.Current;
            try
            {
                EnsureViewRoot();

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
                ETTask.ExceptionHandler += e => ClientTestLog.Instance.Error(e);

                World.Instance.AddSingleton<TimeInfo>();
                // 注意：这一步会改主线程 SynchronizationContext，之后必须 Pump 才能跑完 await
                World.Instance.AddSingleton<FiberManager>();

                Assembly[] assemblies =
                {
                        typeof (World).Assembly, // ET.Core
                        typeof (Entry).Assembly, // ET.Model（客户端）
                        typeof (ET.Client.UIComponent).Assembly, // ET.View
                        typeof (ClientTestHost).Assembly, // 测试程序集：提供 ILog 桩
                };
                World.Instance.AddSingleton<CodeTypes, Assembly[]>(assemblies);

                // ---- 等价 Entry.StartAsync 的模型层初始化 ----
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
                RunSyncCore(ConfigLoader.Instance.LoadAsync(), 120000);

                // 抓一份初始化期间的 Error：Protocol/EventSystem 注册阶段的问题只有这一次机会看到
                InitializeErrors = ClientTestLog.Instance.GetErrors();
                ClientTestLog.Instance.Clear();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(originalContext);
            }
        }

        /// <summary>
        /// 客户端根场景，等价 <c>EntryEvent3_InitClient</c> 里挂上去的业务组件（去掉 GlobalComponent）。
        /// </summary>
        /// <param name="name">场景名，出问题时方便在 Hierarchy 里认。</param>
        /// <param name="withBusinessComponents">false 时只给一个光 Scene（测 ECS 本身用）。</param>
        public static Scene CreateClientScene(string name = "TestClientScene", bool withBusinessComponents = true)
        {
            EnsureInitialized();

            Scene scene = CreateRootScene(SceneType.StateSync, name);
            if (!withBusinessComponents)
            {
                return scene;
            }

            // 与 EntryEvent3_InitClient 一致；GlobalComponent 故意不挂（见类注释）
            scene.AddComponent<PlayerComponent>();
            scene.AddComponent<CurrentScenesComponent>();
            scene.AddComponent<AccountInfoComponent>();
            scene.AddComponent<ServerInfosComponent>();
            scene.AddComponent<RoleInfosComponent>();
            scene.AddComponent<AdventureComponent>();
            scene.AddComponent<BagComponent>();
            scene.AddComponent<ChatComponent>();
            scene.AddComponent<EquipmentsComponent>();
            scene.AddComponent<ForgeComponent>();
            scene.AddComponent<RankComponent>();
            scene.AddComponent<TaskComponent>();
            return scene;
        }

        /// <summary>
        /// 在当前场景里造一个"我的单位"（Unit 挂在 UnitComponent 下，Id 与 PlayerComponent.MyId 一致），
        /// 复刻 <c>UnitFactory.Create</c> + <c>SceneChangeHelper</c> 里最必要的那几步。
        /// </summary>
        public static Unit CreateMyUnit(Scene root, int unitConfigId = 1001)
        {
            Scene currentScene = CurrentScenesComponent.CurrentScene(root) ?? CreateCurrentScene(root);
            UnitComponent unitComponent = currentScene.GetComponent<UnitComponent>();

            long unitId = IdGenerater.Instance.GenerateId();
            Unit unit = unitComponent.AddChildWithId<Unit, int>(unitId, unitConfigId);
            unit.AddComponent<NumericComponent>();

            root.GetComponent<PlayerComponent>().MyId = unitId;
            return unit;
        }

        /// <summary>
        /// 建 CurrentScene（<see cref="SceneType.Current"/>，与 <c>CurrentSceneFactory</c> 同一条路径：
        /// 挂成 CurrentScenesComponent 的子 Scene，共用同一个 Fiber）+ UnitComponent。
        /// </summary>
        public static Scene CreateCurrentScene(Scene root, string name = "TestCurrentScene")
        {
            EnsureInitialized();

            CurrentScenesComponent currentScenesComponent = root.GetComponent<CurrentScenesComponent>();
            if (currentScenesComponent == null)
            {
                throw new InvalidOperationException("root 上没有 CurrentScenesComponent，先走 CreateClientScene");
            }

            Scene currentScene = EntitySceneFactory.CreateScene(currentScenesComponent,
                IdGenerater.Instance.GenerateId(), IdGenerater.Instance.GenerateInstanceId(), SceneType.Current, name);
            currentScenesComponent.Scene = currentScene;
            currentScene.AddComponent<UnitComponent>();
            TestScenes.Add(currentScene);
            return currentScene;
        }

        /// <summary>
        /// 挂 RedDotComponent 并复刻 <c>AfterCreateClientScene_AddComponent</c> 里的节点拓扑
        /// （Root → Role / Forge / Task / UpLevelButton / AddAttribute，全部 isNeedShowNum = false）。
        /// 只挂逻辑层，不碰红点对象的对象池与 UI。
        /// </summary>
        public static RedDotComponent AddRedDot(Scene root)
        {
            RedDotComponent redDotComponent = root.AddComponent<RedDotComponent>();
            redDotComponent.AddRedDotNode("Root", "Role", false);
            redDotComponent.AddRedDotNode("Root", "Forge", false);
            redDotComponent.AddRedDotNode("Root", "Task", false);
            redDotComponent.AddRedDotNode("Root", "UpLevelButton", false);
            redDotComponent.AddRedDotNode("Root", "AddAttribute", false);
            return redDotComponent;
        }

        /// <summary>单步泵：等价客户端 <c>Init.Update()</c>，另外驱动测试自己创建的 Fiber（它们没挂调度器）。</summary>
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

        /// <summary>同步等待 ETTask 完成（内部 Pump），失败会把真实异常抛出来。</summary>
        public static void RunSync(ETTask task, int timeoutMs = DefaultTimeoutMs)
        {
            EnsureInitialized();
            RunSyncCore(task, timeoutMs);
        }

        /// <summary>同步等待 ETTask&lt;T&gt; 完成（内部 Pump）。</summary>
        public static T RunSync<T>(ETTask<T> task, int timeoutMs = DefaultTimeoutMs)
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

        /// <summary>销毁本宿主创建的全部 Scene（连同其下 Entity 与 ENABLE_VIEW 产生的 GameObject）。</summary>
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

        /// <summary>清空收集到的日志（用例开始时调，避免互相污染）。</summary>
        public static void ClearLog()
        {
            ClientTestLog.Instance.Clear();
        }

        /// <summary>整个测试程序集结束时调用：把本宿主建的 Global 根节点收掉。</summary>
        public static void Shutdown()
        {
            DisposeScenes();

            if (createdGlobalRoot != null)
            {
                // 编辑模式下必须用 DestroyImmediate，Destroy 不会立即生效还会刷警告
                UnityEngine.Object.DestroyImmediate(createdGlobalRoot);
                createdGlobalRoot = null;
            }
        }

        // 下面三个 Core 版本不碰 EnsureInitialized，供 Initialize 内部使用（否则递归）
        private static void RunSyncCore(ETTask task, int timeoutMs)
        {
            WaitForCore(() => task.IsCompleted, "ETTask", timeoutMs);
            task.GetAwaiter().GetResult();
        }

        private static T RunSyncCore<T>(ETTask<T> task, int timeoutMs)
        {
            WaitForCore(() => task.IsCompleted, "ETTask<T>", timeoutMs);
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

        /// <summary>
        /// 建一棵独立的、不挂调度器的 Scene。
        ///
        /// 故意不走 <c>FiberManager.Create</c>：那条路会按 StartSceneConfig 拉起一整套进程拓扑
        /// （本机实测 18 个 fiber、网络、DB），用例就不确定了。这里反射调用 Fiber 的 internal 构造，
        /// 只复刻必要的那一步：发 EntryEvent1（给 root 挂 TimerComponent / CoroutineLockComponent /
        /// ObjectWait / MailBoxComponent / ProcessInnerSender）。
        /// </summary>
        private static Scene CreateRootScene(int sceneType, string name)
        {
            ConstructorInfo ctor = typeof (Fiber).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new[] { typeof (int), typeof (int), typeof (int), typeof (string) },
                null);
            if (ctor == null)
            {
                throw new InvalidOperationException("Fiber 的 internal 构造函数签名变了，请同步更新 ClientTestHost.CreateRootScene");
            }

            int fiberId = -1 - Interlocked.Increment(ref sceneSeq);
            Fiber fiber = (Fiber) ctor.Invoke(new object[] { fiberId, 0, sceneType, name });
            TestFibers.Add(fiber);

            Scene scene = fiber.Root;
            InitializeSceneComponents(scene);
            TestScenes.Add(scene);
            return scene;
        }

        /// <summary>
        /// EntryEvent1 的等价物（<c>EntryEvent1_InitShare</c>）：给场景挂框架组件。
        ///
        /// 只有<b>第一个</b>场景能走真实的事件：那个 handler 会顺带
        /// <c>MongoRegister.RegisterStruct&lt;float2/float3/float4/quaternion&gt;()</c>，
        /// 重复发事件会抛 "There is already a serializer registered for type float2"。
        /// 之后的场景只补组件，不再重复注册全局序列化器。
        /// </summary>
        private static void InitializeSceneComponents(Scene scene)
        {
            if (!entryEvent1Published)
            {
                RunSyncCore(EventSystem.Instance.PublishAsync(scene, new EntryEvent1()), DefaultTimeoutMs);
                entryEvent1Published = true;
                return;
            }

            scene.AddComponent<TimerComponent>();
            scene.AddComponent<CoroutineLockComponent>();
            scene.AddComponent<ObjectWait>();
            scene.AddComponent<MailBoxComponent, int>(MailBoxType.UnOrderedMessage);
            scene.AddComponent<ProcessInnerSender>();
        }

        /// <summary>
        /// ENABLE_VIEW 下 Entity 注册会找 <c>Global/Scenes</c>；没有就建一个（结束时 Shutdown 收掉）。
        /// </summary>
        private static void EnsureViewRoot()
        {
            GameObject global = GameObject.Find("Global");
            if (global != null)
            {
                if (GameObject.Find("Global/Scenes") == null)
                {
                    GameObject scenes = new("Scenes");
                    scenes.transform.SetParent(global.transform);
                }

                return;
            }

            createdGlobalRoot = new GameObject("Global");
            GameObject scenesRoot = new("Scenes");
            scenesRoot.transform.SetParent(createdGlobalRoot.transform);
        }
    }
}
