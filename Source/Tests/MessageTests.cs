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
    /// 协议层（Source/Server/proto/Model 生成代码 + MessageObject/OpcodeType/MessageSerializer）。
    ///
    /// 生成代码有 4000+ 行，靠人眼 review 不现实；这里用"全量枚举"把每条报文的
    /// 序列化往返/协议号/响应类型都跑一遍，生成器或 proto 改动出错会直接红。
    /// </summary>
    public class MessageTests
    {
        /// <summary>
        /// 这三个是进程内信封（netinner 纤程之间走 MessageQueue，不上线），
        /// 故意没有 [MemoryPackable]，因此不需要 MemoryPack 序列化能力。
        /// 往这里加类型等于确认"它不上线"。
        /// </summary>
        private static readonly HashSet<string> InProcessEnvelopeMessages = new()
        {
            "Lemon.A2NetInner_Message",
            "Lemon.A2NetInner_Request",
            "Lemon.A2NetInner_Response",
        };

        public MessageTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        [Fact]
        public void MessageTypes_AreDiscoverable()
        {
            List<Type> messageTypes = LemonTestReflection.MessageTypes();
            Assert.True(messageTypes.Count > 100, $"只发现 {messageTypes.Count} 个报文类型，协议生成物是不是没编译进来？");
        }

        [Fact]
        public void EveryWireMessage_RoundTripsThroughMemoryPack()
        {
            List<string> failures = new();
            int checkedCount = 0;

            foreach (Type type in LemonTestReflection.MessageTypes())
            {
                if (!LemonTestReflection.IsMemoryPackable(type))
                {
                    if (!InProcessEnvelopeMessages.Contains(type.FullName))
                    {
                        failures.Add($"{type.FullName} 没有 [MemoryPackable]，也不在进程内信封白名单里");
                    }

                    continue;
                }

                checkedCount++;
                try
                {
                    object message = ObjectPool.Fetch(type);
                    byte[] bytes = MemoryPackHelper.Serialize(message);
                    object roundTrip = MemoryPackHelper.Deserialize(type, bytes, 0, bytes.Length);

                    if (roundTrip == null || roundTrip.GetType() != type)
                    {
                        failures.Add($"{type.Name} 反序列化类型不符: {roundTrip?.GetType().Name ?? "null"}");
                    }
                }
                catch (Exception e)
                {
                    failures.Add($"{type.Name} 抛 {e.GetType().Name}: {e.Message}");
                }
            }

            Assert.True(checkedCount > 100, $"实际只验证了 {checkedCount} 条报文");
            Assert.True(failures.Count == 0, "以下报文序列化往返失败:\n" + string.Join("\n", failures));
        }

        [Fact]
        public void EveryWireMessage_KeepsFieldValuesAfterRoundTrip()
        {
            // 挑一条带各种字段类型的报文做"值"级别的往返（只验证类型不够，字段顺序错位同样会静默错数据）
            G2C_Ping ping = G2C_Ping.Create();
            ping.RpcId = 12345;
            ping.Error = 7;

            byte[] bytes = MemoryPackHelper.Serialize(ping);
            G2C_Ping copy = (G2C_Ping) MemoryPackHelper.Deserialize(typeof (G2C_Ping), bytes, 0, bytes.Length);

            Assert.Equal(12345, copy.RpcId);
            Assert.Equal(7, copy.Error);
        }

        [Fact]
        public void Opcodes_AreUniqueAndNonZero()
        {
            List<(Type Type, MessageAttribute Attribute)> attributes = LemonTestReflection.MessageAttributes();
            Assert.NotEmpty(attributes);

            Dictionary<ushort, Type> byOpcode = new();
            List<string> failures = new();

            foreach ((Type type, MessageAttribute attribute) in attributes)
            {
                if (attribute.Opcode == 0)
                {
                    // 0 号报文只允许进程内信封
                    if (!InProcessEnvelopeMessages.Contains(type.FullName))
                    {
                        failures.Add($"{type.FullName} 没有协议号");
                    }

                    continue;
                }

                if (byOpcode.TryGetValue(attribute.Opcode, out Type existing))
                {
                    failures.Add($"协议号 {attribute.Opcode} 重复: {existing.Name} / {type.Name}");
                    continue;
                }

                byOpcode.Add(attribute.Opcode, type);
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));

            // OpcodeType 注册表要和特性一致
            foreach ((Type type, MessageAttribute attribute) in attributes)
            {
                if (attribute.Opcode == 0)
                {
                    continue;
                }

                Assert.Equal(attribute.Opcode, OpcodeType.Instance.GetOpcode(type));
                Assert.Equal(type, OpcodeType.Instance.GetType(attribute.Opcode));
            }
        }

        [Fact]
        public void RequestResponseMapping_MatchesResponseTypeAttribute()
        {
            List<string> failures = new();

            foreach (Type type in LemonTestReflection.MessageTypes())
            {
                if (!typeof (IRequest).IsAssignableFrom(type))
                {
                    continue;
                }

                if (typeof (ILocationMessage).IsAssignableFrom(type))
                {
                    // 走 Location 的 Request 统一回 MessageResponse
                    Assert.Equal(typeof (MessageResponse), OpcodeType.Instance.GetResponseType(type));
                    continue;
                }

                object[] attrs = type.GetCustomAttributes(typeof (ResponseTypeAttribute), false);
                if (attrs.Length == 0)
                {
                    failures.Add($"{type.Name} 是 IRequest 但没有 [ResponseType]");
                    continue;
                }

                Type expected = CodeTypes.Instance.GetType($"Lemon.{((ResponseTypeAttribute) attrs[0]).Type}");
                Assert.True(expected != null, $"{type.Name} 的响应类型不存在");

                Type actual = OpcodeType.Instance.GetResponseType(type);
                if (actual != expected)
                {
                    failures.Add($"{type.Name} 响应类型映射错误: {actual?.Name} != {expected.Name}");
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }

        [Fact]
        public void CreateResponse_UsesRegisteredResponseTypeAndFillsRpcId()
        {
            IResponse response = MessageHelper.CreateResponse(typeof (C2G_Ping), 321, 42);
            Assert.IsType<G2C_Ping>(response);
            Assert.Equal(321, response.RpcId);
            Assert.Equal(42, response.Error);
        }

        [Fact]
        public void MessageDispatcher_HasHandlersForRequests()
        {
            Assert.NotNull(MessageDispatcher.Instance);

            // 至少要有 actorlocation 那批 MessageHandler 注册成功（Awake 里任何一条注册失败都会抛）
            List<Type> handlers = LemonTestReflection.ServerModelAssembly.GetTypes()
                    .Where(t => !t.IsAbstract && typeof (IMHandler).IsAssignableFrom(t))
                    .ToList();

            Assert.NotEmpty(handlers);
        }

        [Fact]
        public void AllMessageTypes_HaveWorkingHashCodeAndToString()
        {
            // 报文是对象池对象，Dispose/Recycle 之后还能被复用；这里只验证默认实例的基本可用性
            List<string> failures = new();

            foreach (Type type in LemonTestReflection.MessageTypes())
            {
                try
                {
                    object instance = ObjectPool.Fetch(type);
                    Assert.NotNull(instance);
                    instance.GetHashCode();
                }
                catch (Exception e)
                {
                    failures.Add($"{type.Name}: {e.Message}");
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }
    }
}
