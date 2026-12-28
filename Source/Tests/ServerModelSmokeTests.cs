using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lemon;
using Lemon.Tests.Infrastructure;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 服务端 Model 的"体检"用例：不针对具体业务，而是保证整块程序集是可用的。
    ///
    /// 这一组是给"改了公共代码 / 换了 .NET 或 NuGet 版本 / 重新生成了配置协议"时兜底的：
    /// 它红了通常说明整块 Model 编不进 DLL、或某个 [CodeProcess]/[Invoke]/[Event] 注册期就炸了。
    /// </summary>
    public class ServerModelSmokeTests
    {
        public ServerModelSmokeTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        [Fact]
        public void ServerModelAssembly_LoadsWithoutTypeLoadErrors()
        {
            Assembly assembly = LemonTestReflection.ServerModelAssembly;
            Type[] types;

            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                string details = string.Join("\n", e.LoaderExceptions.Where(x => x != null).Select(x => x.Message).Distinct());
                throw new Xunit.Sdk.XunitException($"{assembly.GetName().Name} 有类型加载失败:\n{details}");
            }

            Assert.True(types.Length > 400, $"{assembly.GetName().Name} 只有 {types.Length} 个类型，Model 是不是没进 DLL？");
        }

        [Fact]
        public void CodeTypes_RegisteredAllHandlerAttributes()
        {
            CodeTypes codeTypes = CodeTypes.Instance;
            Assert.NotNull(codeTypes);

            Assert.NotEmpty(codeTypes.GetTypes(typeof (EventAttribute)));
            Assert.NotEmpty(codeTypes.GetTypes(typeof (InvokeAttribute)));
            Assert.NotEmpty(codeTypes.GetTypes(typeof (MessageHandlerAttribute)));
            Assert.NotEmpty(codeTypes.GetTypes(typeof (ConfigAttribute)));

            // [CodeProcess] 单例在初始化时就 Awake 了，这里确认关键几个都在
            Assert.NotNull(EventSystem.Instance);
            Assert.NotNull(MessageDispatcher.Instance);
            Assert.NotNull(NumericWatcherNode.Instance);
            Assert.NotNull(OpcodeType.Instance);
            Assert.NotNull(ObjectPool.Instance);
            Assert.NotNull(IdGenerater.Instance);
            Assert.NotNull(TimeInfo.Instance);
            Assert.NotNull(ConfigLoader.Instance);
        }

        [Fact]
        public void WorldSingletons_AreReadyForBusinessLogic()
        {
            Assert.Equal(1, Options.Instance.Process);
            Assert.Equal("StateSync", Options.Instance.SceneName);
            Assert.NotNull(World.Instance);
            Assert.NotNull(FiberManager.Instance);
            Assert.NotNull(SceneTypeSingleton.Instance);
            Assert.NotNull(MessageQueue.Instance);
        }

        [Fact]
        public void SceneTypeNames_RoundTripThroughSingleton()
        {
            Dictionary<int, string> all = SceneTypeSingleton.Instance.GetAll();
            Assert.NotEmpty(all);

            // SceneType.All(=0) 是"匹配所有场景"的通配符，不是真实场景类型：
            // GetSceneType 见到 0 会当成查不到而抛异常。这里显式把它排除并单独断言，
            // 免得以后有人把 0 当普通场景用。
            Assert.Equal(0, SceneType.All);

            foreach ((int sceneType, string name) in all)
            {
                if (sceneType == SceneType.All)
                {
                    Assert.Equal("All", name);
                    continue;
                }

                Assert.Equal(sceneType, SceneTypeSingleton.Instance.GetSceneType(name));
                Assert.Equal(name, SceneTypeSingleton.Instance.GetSceneName(sceneType));
            }
        }

        [Fact]
        public void SceneTypeSingleton_WildcardZero_IsNotARealSceneType()
        {
            Assert.Throws<Exception>(() => SceneTypeSingleton.Instance.GetSceneType("All"));

            // 0 在 IsSame 里是通配符：任何场景类型都跟它"相同"
            Assert.True(SceneTypeSingleton.IsSame(0, SceneType.Map));
            Assert.True(SceneTypeSingleton.IsSame(SceneType.Map, 0));
            Assert.False(SceneTypeSingleton.IsSame(SceneType.Map, SceneType.Gate));
        }

        [Fact]
        public void SceneTypeSingleton_UnknownName_Throws()
        {
            Assert.Throws<Exception>(() => SceneTypeSingleton.Instance.GetSceneType("NoSuchSceneType"));
        }

        [Fact]
        public void LemonTestHost_LoadsEveryConfigTableFromDisk()
        {
            // 兜底：如果 Config/Bytes 没生成或路径变了，这条会红，而不是让别的用例莫名其妙失败
            Dictionary<Type, byte[]> bytes = LemonTestHost.GetConfigBytes();

            Assert.NotEmpty(bytes);
            Assert.All(bytes, kv => Assert.True(kv.Value.Length > 0, $"{kv.Key.Name}.bytes 为空"));
        }

        [Fact]
        public void BootProducesNoErrorLog()
        {
            string[] errors = LemonTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, "启动/加载期间产生 Error 日志:\n" + string.Join("\n", errors.Take(5)));
        }
    }
}
