using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Lemon.ClientTests
{
    /// <summary>
    /// 客户端协议层：协议号注册、请求/响应配对、序列化往返、对象池语义。
    ///
    /// 这里测的是**客户端那一份** Lemon.Model 里的协议类
    /// （Godot/Client/Model/proto/*.cs，和服务端同名文件内容一致，但是独立编译的一份）。
    /// 客户端侧最常见的事故是：协议号重复/为 0、请求找不到响应类型、往返丢字段（字段没标
    /// [MemoryPackOrder]），这些都不会在编译期报错。
    /// </summary>
    public class ClientProtoTests: ClientTestBase
    {
        [Test]
        public void HostInitialization_ProducesNoError()
        {
            string[] errors = ClientTestHost.InitializeErrors;
            Assert.AreEqual(0, errors.Length,
                    "客户端宿主初始化（配表 + OpcodeType + EventSystem 注册）产生了 Error：\n" + string.Join("\n", errors));
        }

        [Test]
        public void MessageFactory_DefaultIsNotPooled()
        {
            C2M_SellItem message = C2M_SellItem.Create();
            Assert.IsNotNull(message);
            Assert.IsFalse(message.IsFromPool, "默认 Create() 不应该走对象池（出池对象字段是脏的，用例之间会串味）");

            C2M_SellItem pooled = C2M_SellItem.Create(true);
            Assert.IsTrue(pooled.IsFromPool);

            pooled.Dispose();
            message.Dispose();
        }

        [Test]
        public void PooledMessage_DisposeResetsFields()
        {
            C2M_SellItem message = C2M_SellItem.Create(true);
            message.RpcId = 7;
            message.ItemUid = 123456789L;

            message.Dispose();

            // Dispose 只是回收，引用仍然可读；字段必须被清空，否则出池复用会带脏值
            Assert.AreEqual(0, message.RpcId);
            Assert.AreEqual(0L, message.ItemUid);
        }

        [Test]
        public void MessageWith_ReturnsSameInstanceAndAppliesMutation()
        {
            C2M_SellItem message = C2M_SellItem.Create();

            C2M_SellItem same = message.With(m => m.ItemUid = 42);

            Assert.AreSame(message, same, "With 必须返回同一个实例，不是克隆");
            Assert.AreEqual(42L, message.ItemUid);
            message.Dispose();
        }

        [Test]
        public void MemoryPackRoundTrip_PreservesScalarFields()
        {
            C2M_SellItem message = C2M_SellItem.Create();
            message.RpcId = 3;
            message.ItemUid = 900000123L;

            byte[] bytes = MemoryPackHelper.Serialize(message);
            Assert.Greater(bytes.Length, 0);

            C2M_SellItem clone = (C2M_SellItem) MemoryPackHelper.Deserialize(typeof (C2M_SellItem), bytes, 0, bytes.Length);
            Assert.AreEqual(message.RpcId, clone.RpcId);
            Assert.AreEqual(message.ItemUid, clone.ItemUid);

            message.Dispose();
            clone.Dispose();
        }

        [Test]
        public void MemoryPackRoundTrip_PreservesNestedList()
        {
            M2C_AllItemList message = M2C_AllItemList.Create();
            message.ContainerType = (int) ItemContainerType.Bag;
            message.ItemInfoList.Add(new ItemInfo { ItemUid = 11, ItemConfigId = 1001, ItemQulity = 3 });
            message.ItemInfoList.Add(new ItemInfo { ItemUid = 12, ItemConfigId = 1013, ItemQulity = 0 });

            byte[] bytes = MemoryPackHelper.Serialize(message);
            M2C_AllItemList clone = (M2C_AllItemList) MemoryPackHelper.Deserialize(typeof (M2C_AllItemList), bytes, 0, bytes.Length);

            Assert.AreEqual((int) ItemContainerType.Bag, clone.ContainerType);
            Assert.AreEqual(2, clone.ItemInfoList.Count);
            Assert.AreEqual(11L, clone.ItemInfoList[0].ItemUid);
            Assert.AreEqual(1001, clone.ItemInfoList[0].ItemConfigId);
            Assert.AreEqual(3, clone.ItemInfoList[0].ItemQulity);
            Assert.AreEqual(1013, clone.ItemInfoList[1].ItemConfigId);

            message.Dispose();
            clone.Dispose();
        }

        [Test]
        public void MongoClone_PreservesScalarFields()
        {
            // ProtoObject.Clone() 走的是 MongoHelper（BSON），和 MemoryPack 是两条独立路径：
            // 标了 [BsonIgnore] 的字段在这里会丢，两边口径不一致就会在"回包重放/缓存"场景翻车。
            M2C_SellItem response = M2C_SellItem.Create();
            response.RpcId = 5;
            response.Error = ErrorCode.ERR_ItemNotExist;
            response.Message = "not exist";

            M2C_SellItem clone = (M2C_SellItem) response.Clone();

            Assert.AreEqual(5, clone.RpcId);
            Assert.AreEqual(ErrorCode.ERR_ItemNotExist, clone.Error);
            Assert.AreEqual("not exist", clone.Message);

            response.Dispose();
        }

        /// <summary>
        /// 协议号故意是 0 的报文：信封 / 进程内通知。真正的 opcode 在内层消息或根本不发到对端。
        /// 这份白名单是"显式登记"：新增一个 0 协议号报文必须在这里加一行，否则用例会红。
        /// </summary>
        private static readonly string[] OpcodeLessMessages =
        {
                "A2NetClient_Message", // Actor → NetClient 的信封，opcode 在内层 MessageObject 上
                "A2NetClient_Request",
                "A2NetClient_Response",
                "NetClient2Main_SessionDispose", // 进程内（Main → NetClient）通知，不过网
        };

        [Test]
        public void EveryMessageType_HasNonZeroOpcode_ExceptRegisteredEnvelopes()
        {
            List<string> bad = new();
            List<string> zeroOpcodeNames = new();

            foreach (Type messageType in ClientTestReflection.MessageTypes())
            {
                object[] attributes = messageType.GetCustomAttributes(typeof (MessageAttribute), true);
                if (attributes.Length == 0)
                {
                    bad.Add($"{messageType.Name} 没有 [Message] 标注");
                    continue;
                }

                MessageAttribute attribute = (MessageAttribute) attributes[0];
                if (attribute.Opcode == 0)
                {
                    zeroOpcodeNames.Add(messageType.Name);
                }
            }

            foreach (string name in zeroOpcodeNames)
            {
                if (Array.IndexOf(OpcodeLessMessages, name) < 0)
                {
                    bad.Add($"{name} 的协议号是 0（发出去对端认不出）；若确实是信封/进程内消息，请登记到 OpcodeLessMessages");
                }
            }

            foreach (string name in OpcodeLessMessages)
            {
                if (!zeroOpcodeNames.Contains(name))
                {
                    bad.Add($"{name} 已经不再是 0 协议号了，请更新 OpcodeLessMessages 白名单");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void OpcodeMap_IsBidirectional()
        {
            List<string> bad = new();

            foreach ((Type type, MessageAttribute attribute) in ClientTestReflection.MessageAttributes())
            {
                if (attribute.Opcode == 0)
                {
                    continue;
                }

                ushort opcode = OpcodeType.Instance.GetOpcode(type);
                if (opcode != attribute.Opcode)
                {
                    bad.Add($"{type.Name} 协议号不一致：OpcodeType 里={opcode}，标注={attribute.Opcode}");
                    continue;
                }

                Type resolved = OpcodeType.Instance.GetType(opcode);
                if (resolved != type)
                {
                    bad.Add($"协议号 {opcode} 反查得到 {resolved?.Name}，不是 {type.Name}（协议号重复？）");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void EveryRequestType_HasResponseType()
        {
            List<string> bad = new();

            foreach (Type messageType in ClientTestReflection.MessageTypes())
            {
                if (!typeof (IRequest).IsAssignableFrom(messageType))
                {
                    continue;
                }

                try
                {
                    Type response = OpcodeType.Instance.GetResponseType(messageType);
                    if (response == null)
                    {
                        bad.Add($"{messageType.Name} 的响应类型解析为 null");
                    }
                }
                catch (Exception e)
                {
                    bad.Add($"{messageType.Name} 找不到响应类型：{e.Message}");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void KnownMessageOpcode_IsStable()
        {
            // 协议号一旦上线就不能改（前后端/热更版本要对齐），这里把最常用的几条钉死。
            // 期望值来自 Source/Cfg/Proto/GameOuter.proto 导出后的 GameOuter 常量表。
            Assert.AreEqual(GameOuter.C2M_SellItem, OpcodeType.Instance.GetOpcode(typeof (C2M_SellItem)));
            Assert.AreEqual(GameOuter.M2C_SellItem, OpcodeType.Instance.GetOpcode(typeof (M2C_SellItem)));
            Assert.AreEqual(12042, (int) GameOuter.C2M_SellItem, "协议号改了就必须同步前后端与热更，先确认再动这里");
            Assert.AreEqual(12043, (int) GameOuter.M2C_SellItem);
        }
    }
}
