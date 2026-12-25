using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ET;
using ET.Server;
using ET.Tests.Infrastructure;
using Xunit;

namespace ET.Tests
{
    /// <summary>
    /// 帧同步模块的「接线表」：场景类型、启服配置、消息 handler、纤程初始化。
    ///
    /// 移植时最容易错的就是这些整数/字符串把手（SceneType 名字、MessageHandler 上的场景类型、
    /// StartSceneConfig 的 SceneType 列）。错了多半要等运行期才炸，而且很多异常会被 Log.Error 吞掉，
    /// 所以这里把静态接线全部断言一遍。
    ///
    /// 注意：本测试工程只引用服务端 ET.Model，客户端 handler（Godot/Client/Model/lockstep）不在程序集里，
    /// 客户端接线靠编译期 + 实机验证。
    /// </summary>
    public class LockStepModuleTests
    {
        public LockStepModuleTests()
        {
            EtTestHost.EnsureInitialized();
            EtTestHost.ClearLog();
        }

        private static readonly int[] LockStepServerSceneTypes =
        {
            SceneType.Gate, SceneType.LSMatch, SceneType.LSMap, SceneType.LSRoomRoot,
        };

        [Fact]
        public void SceneTypeConstants_AreUnique()
        {
            // PackageType.LockStep 最初取 11，与 PackageType.Game 撞值，SceneTypeSingleton 的 DoubleMap
            // 直接抛 "double map add fail: 11001 LSRoomRoot"。这条用例把这个坑钉死。
            List<FieldInfo> fields = typeof (SceneType)
                    .GetFields(BindingFlags.Static | BindingFlags.Public)
                    .Where(field => field.FieldType == typeof (int))
                    .ToList();
            Assert.NotEmpty(fields);

            Dictionary<int, string> byValue = new();
            HashSet<string> names = new();
            List<string> failures = new();
            foreach (FieldInfo field in fields)
            {
                int value = (int) field.GetValue(null);
                if (byValue.TryGetValue(value, out string sameValue))
                {
                    failures.Add($"{field.Name}={value} 与 {sameValue} 撞值");
                }
                else
                {
                    byValue.Add(value, field.Name);
                }

                if (!names.Add(field.Name))
                {
                    failures.Add($"重名字段 {field.Name}");
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }

        [Fact]
        public void LockStepSceneTypes_ResolveByName()
        {
            Assert.Equal(SceneType.LSRoomRoot, SceneTypeSingleton.Instance.GetSceneType(nameof (SceneType.LSRoomRoot)));
            Assert.Equal(SceneType.LSMatch, SceneTypeSingleton.Instance.GetSceneType(nameof (SceneType.LSMatch)));
            Assert.Equal(SceneType.LSMap, SceneTypeSingleton.Instance.GetSceneType(nameof (SceneType.LSMap)));
            Assert.Equal(SceneType.LSLockStepServer,
                SceneTypeSingleton.Instance.GetSceneType(nameof (SceneType.LSLockStepServer)));
            Assert.Equal(SceneType.LSLockStepClient,
                SceneTypeSingleton.Instance.GetSceneType(nameof (SceneType.LSLockStepClient)));

            // 反查：配置表里 SceneType 列写的是名字，StartSceneConfig.EndInit 靠它算 Type
            Assert.Equal(nameof (SceneType.LSMap), SceneTypeSingleton.Instance.GetSceneName(SceneType.LSMap));
        }

        [Fact]
        public void StartSceneConfig_HasLockStepScenes()
        {
            // 来自 StartSceneConfig@s.xlsx 的 LockStep 工作表：401 LSMatch / 402 LSMap
            StartSceneConfig match = StartSceneConfigCategory.Instance.GetOneBySceneType(1, SceneType.LSMatch);
            Assert.NotNull(match);
            Assert.Equal("LSMatch", match.Name);
            Assert.Equal("LSMatch", match.SceneType);
            Assert.Equal(401, match.Id);
            Assert.Equal(1, match.Process);
            Assert.Equal(1, match.Zone);
            Assert.Equal(SceneType.LSMatch, match.Type);

            StartSceneConfig map = StartSceneConfigCategory.Instance.GetOneBySceneType(1, SceneType.LSMap);
            Assert.NotNull(map);
            Assert.Equal("LSMap", map.Name);
            Assert.Equal("LSMap", map.SceneType);
            Assert.Equal(402, map.Id);
            Assert.Equal(1, map.Process);
            Assert.Equal(1, map.Zone);
            Assert.Equal(SceneType.LSMap, map.Type);
        }

        [Fact]
        public void LockStepFiberInit_IsRegisteredForServerSceneTypes()
        {
            // 起服时 EntryEvent2_InitServer 按配置逐条 FiberManager.Create，靠 [Invoke(SceneType)] 找初始化器；
            // 缺一个就是"场景起来了但没组件"，且只在日志里能看到。
            HashSet<long> invokeTypes = new();
            foreach (Type type in EtTestReflection.ServerModelAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                object[] attributes = type.GetCustomAttributes(typeof (InvokeAttribute), true);
                if (attributes.Length == 0)
                {
                    continue;
                }

                if (!typeof (AInvokeHandler<FiberInit, ETTask>).IsAssignableFrom(type))
                {
                    continue;
                }

                invokeTypes.Add(((InvokeAttribute) attributes[0]).Type);
            }

            foreach (int sceneType in new[] { SceneType.LSMatch, SceneType.LSMap, SceneType.LSRoomRoot })
            {
                Assert.Contains(sceneType, invokeTypes);
            }
        }

        [Fact]
        public void FiberInit_LSMatch_AddsExpectedComponents()
        {
            Scene scene = EtTestHost.CreateScene(SceneType.LSMatch, "LSMatch");
            EtTestHost.RunSync(EventSystem.Instance.Invoke<FiberInit, ETTask>(SceneType.LSMatch,
                new FiberInit() { Fiber = scene.Fiber }));

            Assert.NotNull(scene.GetComponent<MailBoxComponent>());
            Assert.NotNull(scene.GetComponent<TimerComponent>());
            Assert.NotNull(scene.GetComponent<CoroutineLockComponent>());
            Assert.NotNull(scene.GetComponent<ProcessInnerSender>());
            Assert.NotNull(scene.GetComponent<MessageSender>());
            Assert.NotNull(scene.GetComponent<MatchComponent>());
            Assert.NotNull(scene.GetComponent<LocationProxyComponent>());
            Assert.NotNull(scene.GetComponent<MessageLocationSenderComponent>());

            Assert.Empty(EtTestHost.Log.GetErrors());
        }

        [Fact]
        public void FiberInit_LSMap_AddsExpectedComponents()
        {
            Scene scene = EtTestHost.CreateScene(SceneType.LSMap, "LSMap");
            EtTestHost.RunSync(EventSystem.Instance.Invoke<FiberInit, ETTask>(SceneType.LSMap,
                new FiberInit() { Fiber = scene.Fiber }));

            Assert.NotNull(scene.GetComponent<MailBoxComponent>());
            Assert.NotNull(scene.GetComponent<TimerComponent>());
            Assert.NotNull(scene.GetComponent<CoroutineLockComponent>());
            Assert.NotNull(scene.GetComponent<ProcessInnerSender>());
            Assert.NotNull(scene.GetComponent<MessageSender>());
            Assert.NotNull(scene.GetComponent<RoomManagerComponent>());
            Assert.NotNull(scene.GetComponent<LocationProxyComponent>());
            Assert.NotNull(scene.GetComponent<MessageLocationSenderComponent>());

            Assert.Empty(EtTestHost.Log.GetErrors());
        }

        [Fact]
        public void FiberInit_LSRoomRoot_AddsExpectedComponents()
        {
            Scene scene = EtTestHost.CreateScene(SceneType.LSRoomRoot, "LSRoomRoot");
            EtTestHost.RunSync(EventSystem.Instance.Invoke<FiberInit, ETTask>(SceneType.LSRoomRoot,
                new FiberInit() { Fiber = scene.Fiber }));

            Assert.NotNull(scene.GetComponent<MailBoxComponent>());
            Assert.NotNull(scene.GetComponent<TimerComponent>());
            Assert.NotNull(scene.GetComponent<CoroutineLockComponent>());
            Assert.NotNull(scene.GetComponent<ProcessInnerSender>());
            Assert.NotNull(scene.GetComponent<MessageSender>());
            Assert.NotNull(scene.GetComponent<LocationProxyComponent>());
            Assert.NotNull(scene.GetComponent<MessageLocationSenderComponent>());

            Assert.Empty(EtTestHost.Log.GetErrors());
        }

        private static List<Type> HandlerTypesFor(Type messageType)
        {
            List<Type> result = new();
            foreach (Type type in EtTestReflection.ServerModelAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                if (!typeof (IMHandler).IsAssignableFrom(type) && !typeof (IMessageSessionHandler).IsAssignableFrom(type))
                {
                    continue;
                }

                for (Type baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
                {
                    if (!baseType.IsGenericType)
                    {
                        continue;
                    }

                    if (baseType.GetGenericArguments().Contains(messageType))
                    {
                        result.Add(type);
                        break;
                    }
                }
            }

            return result;
        }

        private static int GetHandlerSceneType(Type handlerType)
        {
            object[] attributes = handlerType.GetCustomAttributes(typeof (MessageHandlerAttribute), true);
            if (attributes.Length > 0)
            {
                return ((MessageHandlerAttribute) attributes[0]).SceneType;
            }

            attributes = handlerType.GetCustomAttributes(typeof (MessageSessionHandlerAttribute), true);
            if (attributes.Length > 0)
            {
                return ((MessageSessionHandlerAttribute) attributes[0]).SceneType;
            }

            throw new Exception($"handler 上没有 [MessageHandler]/[MessageSessionHandler]: {handlerType.FullName}");
        }

        [Theory]
        [InlineData(typeof (C2G_Match), SceneType.Gate)]
        [InlineData(typeof (Match2G_NotifyMatchSuccess), SceneType.Gate)]
        [InlineData(typeof (G2Match_Match), SceneType.LSMatch)]
        [InlineData(typeof (Match2Map_GetRoom), SceneType.LSMap)]
        [InlineData(typeof (RoomManager2Room_Init), SceneType.LSRoomRoot)]
        [InlineData(typeof (C2Room_ChangeSceneFinish), SceneType.LSRoomRoot)]
        [InlineData(typeof (C2Room_CheckHash), SceneType.LSRoomRoot)]
        [InlineData(typeof (G2Room_Reconnect), SceneType.LSRoomRoot)]
        [InlineData(typeof (FrameMessage), SceneType.LSRoomRoot)]
        public void LockStepMessage_HasHandlerOnExpectedSceneType(Type messageType, int expectedSceneType)
        {
            List<Type> handlers = HandlerTypesFor(messageType);
            Assert.True(handlers.Count > 0, $"{messageType.Name} 没有任何 handler");

            List<int> sceneTypes = handlers.Select(GetHandlerSceneType).Distinct().ToList();
            Assert.Contains(expectedSceneType, sceneTypes);
        }

        [Fact]
        public void LockStepMessageHandlers_DoNotLeakToOtherSceneTypes()
        {
            // 移植时把客户端事件从 SceneType.LockStep 改成 SceneType.StateSync，但服务端 handler
            // 必须留在 LSMatch/LSMap/LSRoomRoot/Gate 上；漂到别的场景类型上等于收不到消息。
            Type[] lockStepMessages =
            {
                typeof (C2G_Match), typeof (G2C_Match), typeof (Match2G_NotifyMatchSuccess),
                typeof (C2Room_ChangeSceneFinish), typeof (Room2C_Start), typeof (FrameMessage),
                typeof (OneFrameInputs), typeof (Room2C_AdjustUpdateTime), typeof (C2Room_CheckHash),
                typeof (Room2C_CheckHashFail), typeof (G2C_Reconnect), typeof (G2Match_Match),
                typeof (Match2G_Match), typeof (Match2Map_GetRoom), typeof (Map2Match_GetRoom),
                typeof (G2Room_Reconnect), typeof (Room2G_Reconnect), typeof (RoomManager2Room_Init),
                typeof (Room2RoomManager_Init),
            };

            List<string> failures = new();
            foreach (Type messageType in lockStepMessages)
            {
                foreach (Type handler in HandlerTypesFor(messageType))
                {
                    int sceneType = GetHandlerSceneType(handler);
                    if (!LockStepServerSceneTypes.Contains(sceneType))
                    {
                        failures.Add($"{handler.Name} 处理 {messageType.Name} 的场景类型是 {sceneType}，" +
                                $"不在 {string.Join("/", LockStepServerSceneTypes)} 里");
                    }
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }

        [Fact]
        public void LockStepEntryEvent_RegistersTrueSyncBsonStructs()
        {
            // Entity.ToBson/ToJson 走 Bson，TrueSync 的定点结构体必须先注册 StructBsonSerialize；
            // 注册发生在 EntryEvent1（SceneType.StateSync），这里断言处理器存在且没有多余报错。
            bool found = false;
            foreach (Type type in EtTestReflection.ServerModelAssembly.GetTypes())
            {
                if (!typeof (AEvent<Scene, EntryEvent1>).IsAssignableFrom(type))
                {
                    continue;
                }

                object[] attributes = type.GetCustomAttributes(typeof (EventAttribute), true);
                if (attributes.Length == 0)
                {
                    continue;
                }

                if (((EventAttribute) attributes[0]).SceneType == SceneType.StateSync)
                {
                    found = true;
                }
            }

            Assert.True(found, "没找到 EntryEvent1 的帧同步注册事件（Bson 结构体注册会失效）");

            // 再创建几个 Scene（每个都会发布一次 EntryEvent1）：注册必须幂等，不能重复注册报错
            EtTestHost.CreateScene();
            EtTestHost.CreateScene();
            Assert.Empty(EtTestHost.Log.GetErrors());
        }
    }
}
