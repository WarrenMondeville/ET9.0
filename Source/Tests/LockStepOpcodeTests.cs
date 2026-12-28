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
    /// 帧同步协议：号段、注册、请求/响应配对。
    ///
    /// 全局的"opcode 唯一"由 MessageTests 覆盖；这里盯的是帧同步特有的两件事：
    /// 1. 号段必须留在 Outer(10001~20000) / Inner(20001~40000) 里，且不能和 statesync 撞（撞了 GetType 会返回别人）；
    /// 2. proto 里的 // ResponseType 注释写错会导致 RPC 永远收不到响应，这里把 5 对请求/响应钉死。
    /// </summary>
    public class LockStepOpcodeTests
    {
        public LockStepOpcodeTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        private static List<(string Name, ushort Opcode)> OpcodesOf(Type protoClass)
        {
            List<(string, ushort)> result = new();
            foreach (FieldInfo field in protoClass.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (!field.IsLiteral || field.FieldType != typeof (ushort))
                {
                    continue;
                }

                result.Add((field.Name, (ushort) field.GetRawConstantValue()));
            }

            result.Sort((a, b) => a.Item2.CompareTo(b.Item2));
            return result;
        }

        [Fact]
        public void OuterOpcodes_AreInOuterRangeAndUnique()
        {
            List<(string Name, ushort Opcode)> opcodes = OpcodesOf(typeof (LockStepOuter));
            Assert.Equal(12, opcodes.Count);

            Assert.Equal(opcodes.Count, opcodes.Select(o => o.Opcode).Distinct().Count());
            foreach ((string name, ushort opcode) in opcodes)
            {
                Assert.InRange(opcode, OpcodeRangeDefine.OuterMinOpcode, OpcodeRangeDefine.OuterMaxOpcode);
                Assert.False(string.IsNullOrEmpty(name));
            }

            // 起始号是 13001，生成器对第一条消息先 ++，所以第一条是 13002
            Assert.Equal((ushort) 13002, opcodes[0].Opcode);
        }

        [Fact]
        public void InnerOpcodes_AreInInnerRangeAndUnique()
        {
            List<(string Name, ushort Opcode)> opcodes = OpcodesOf(typeof (LockStepInner));
            Assert.Equal(8, opcodes.Count);

            Assert.Equal(opcodes.Count, opcodes.Select(o => o.Opcode).Distinct().Count());
            foreach ((string name, ushort opcode) in opcodes)
            {
                Assert.InRange(opcode, OpcodeRangeDefine.InnerMinOpcode, OpcodeRangeDefine.InnerMaxOpcode);
                Assert.False(string.IsNullOrEmpty(name));
            }

            Assert.Equal((ushort) 23002, opcodes[0].Opcode);
        }

        [Fact]
        public void LockStepOpcodes_MapToOwnMessageTypes()
        {
            // 如果号段与 statesync/game 撞了，GetType 会返回别的类型（或 DoubleMap 直接抛），这里能立刻发现
            List<string> failures = new();
            foreach (Type protoClass in new[] { typeof (LockStepOuter), typeof (LockStepInner) })
            {
                foreach ((string name, ushort opcode) in OpcodesOf(protoClass))
                {
                    Type expected = LemonTestReflection.ServerModelAssembly.GetType($"Lemon.{name}");
                    if (expected == null)
                    {
                        failures.Add($"{protoClass.Name}.{name}: 找不到同名消息类型 Lemon.{name}");
                        continue;
                    }

                    Type actual;
                    try
                    {
                        actual = OpcodeType.Instance.GetType(opcode);
                    }
                    catch (Exception e)
                    {
                        failures.Add($"{protoClass.Name}.{name}={opcode}: GetType 失败 {e.Message}");
                        continue;
                    }

                    if (actual != expected)
                    {
                        failures.Add($"{protoClass.Name}.{name}={opcode}: 注册成了 {actual.Name}");
                    }

                    if (OpcodeType.Instance.GetOpcode(expected) != opcode)
                    {
                        failures.Add($"{protoClass.Name}.{name}: GetOpcode(type)={OpcodeType.Instance.GetOpcode(expected)}，期望 {opcode}");
                    }
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }

        [Theory]
        [InlineData(typeof (C2G_Match), typeof (G2C_Match))]
        [InlineData(typeof (G2Match_Match), typeof (Match2G_Match))]
        [InlineData(typeof (Match2Map_GetRoom), typeof (Map2Match_GetRoom))]
        [InlineData(typeof (G2Room_Reconnect), typeof (Room2G_Reconnect))]
        [InlineData(typeof (RoomManager2Room_Init), typeof (Room2RoomManager_Init))]
        public void LockStepRequests_HaveExpectedResponseType(Type requestType, Type responseType)
        {
            Assert.Equal(responseType, OpcodeType.Instance.GetResponseType(requestType));
        }

        [Fact]
        public void LockStepSceneMessages_AreNotRequests()
        {
            // 房间/客户端之间的帧消息都是 IMessage（不配对响应），别被误标成 IRequest
            Type[] messages =
            {
                typeof (Match2G_NotifyMatchSuccess), typeof (Room2C_Start), typeof (FrameMessage),
                typeof (OneFrameInputs), typeof (Room2C_AdjustUpdateTime), typeof (Room2C_CheckHashFail),
                typeof (G2C_Reconnect), typeof (LockStepUnitInfo),
            };

            foreach (Type type in messages)
            {
                Assert.True(typeof (IMessage).IsAssignableFrom(type), $"{type.Name} 不是 IMessage");
                Assert.False(typeof (IRequest).IsAssignableFrom(type), $"{type.Name} 不该是 IRequest");
            }
        }

        [Fact]
        public void RoomMessages_ExposePlayerId()
        {
            // Gate 收到后靠 PlayerId 填玩家 id 再转发给房间；接口丢了字段就是转发到 0 号房间
            Assert.True(typeof (IRoomMessage).IsAssignableFrom(typeof (C2Room_ChangeSceneFinish)));
            Assert.True(typeof (IRoomMessage).IsAssignableFrom(typeof (C2Room_CheckHash)));

            C2Room_ChangeSceneFinish changeSceneFinish = C2Room_ChangeSceneFinish.Create();
            changeSceneFinish.PlayerId = 42L;
            Assert.Equal(42L, ((IRoomMessage) changeSceneFinish).PlayerId);

            C2Room_CheckHash checkHash = C2Room_CheckHash.Create();
            checkHash.PlayerId = 7L;
            checkHash.Frame = 3;
            checkHash.Hash = 99L;
            Assert.Equal(7L, ((IRoomMessage) checkHash).PlayerId);
            Assert.Equal(3, checkHash.Frame);
            Assert.Equal(99L, checkHash.Hash);
        }
    }
}
