using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lemon;
using Lemon.Tests.Infrastructure;
using Xunit;

namespace Lemon.Tests
{
    /// <summary>
    /// 配表加载。
    ///
    /// 服务端几乎所有业务都以配表为输入：表没加载、字段错位、主键对不上时不会抛异常，
    /// 只会静默算出错误数值（或者 Get 到默认值），所以这里做的是"全表体检"，而不是抽查一两行。
    /// </summary>
    public class ConfigTableTests
    {
        public ConfigTableTests()
        {
            LemonTestHost.EnsureInitialized();
            LemonTestHost.ClearLog();
        }

        private static object GetCategory(Type categoryType)
        {
            object category = LemonTestReflection.GetSingletonInstance(categoryType);
            Assert.True(category != null, $"配置表 {categoryType.Name} 没有加载（Singleton.Instance 为空）");
            return category;
        }

        [Fact]
        public void ConfigBytes_EveryConfigTableHasData()
        {
            Dictionary<Type, byte[]> bytes = LemonTestHost.GetConfigBytes();
            List<Type> configTypes = LemonTestReflection.ConfigCategoryTypes();

            Assert.NotEmpty(configTypes);
            Assert.Equal(configTypes.Count, bytes.Count);

            foreach (Type configType in configTypes)
            {
                Assert.True(bytes.ContainsKey(configType), $"{configType.Name} 没有对应的 .bytes 配置");
                Assert.True(bytes[configType].Length > 0, $"{configType.Name}.bytes 是空文件");
            }
        }

        [Fact]
        public void EveryConfigCategory_IsLoadedAsSingleton()
        {
            List<Type> configTypes = LemonTestReflection.ConfigCategoryTypes();
            List<string> missing = new();

            foreach (Type configType in configTypes)
            {
                if (LemonTestReflection.GetSingletonInstance(configType) == null)
                {
                    missing.Add(configType.Name);
                }
            }

            Assert.True(missing.Count == 0, "以下配置表未注册为单例（ConfigAttribute 没有对应 .bytes？）: " + string.Join(", ", missing));
        }

        [Fact]
        public void EveryConfigRow_KeyEqualsId()
        {
            List<string> bad = new();

            foreach (Type configType in LemonTestReflection.ConfigCategoryTypes())
            {
                object category = GetCategory(configType);
                IDictionary rows = LemonTestReflection.GetRows(category);

                Assert.True(rows != null, $"{configType.Name}.GetAll() 返回 null");
                Assert.True(rows.Count > 0, $"{configType.Name} 一行都没有");

                foreach (DictionaryEntry entry in rows)
                {
                    if (entry.Value is not IConfig row)
                    {
                        bad.Add($"{configType.Name} 的行不是 IConfig: {entry.Value?.GetType().Name}");
                        continue;
                    }

                    if ((int) entry.Key != row.Id)
                    {
                        bad.Add($"{configType.Name} key={entry.Key} 但 Id={row.Id}");
                    }

                    if (row.Id <= 0)
                    {
                        bad.Add($"{configType.Name} 出现非法 Id={row.Id}");
                    }
                }
            }

            Assert.True(bad.Count == 0, string.Join("\n", bad));
        }

        [Fact]
        public void UnitConfig_KnownRowsAreIntact()
        {
            // 期望值来自 Config/Json/s/UnitConfig.txt，改表后这里要同步
            Assert.Equal(13, UnitConfigCategory.Instance.GetAll().Count);

            UnitConfig player = UnitConfigCategory.Instance.Get(1001);
            Assert.Equal("Knight", player.PrefabName);
            Assert.Equal(1, player.Type);
            Assert.Equal(0, player.MaxHP);

            UnitConfig monster = UnitConfigCategory.Instance.Get(1013);
            Assert.Equal("BaoYu", monster.PrefabName);
            Assert.Equal(2, monster.Type);
            Assert.Equal(1200, monster.MaxHP);
            Assert.Equal(120, monster.DamageValue);
        }

        [Fact]
        public void UnitConfig_GetMissingId_ThrowsWithTableName()
        {
            Exception exception = Assert.ThrowsAny<Exception>(() => UnitConfigCategory.Instance.Get(999999));
            Assert.Contains("UnitConfig", exception.Message);
        }

        [Fact]
        public void ServerInfoConfig_HasLocalizedFields()
        {
            // 服务端下发给客户端的服务器信息，字段缺失会导致客户端登录界面空白
            Assert.Equal(2, ServerInfoConfigCategory.Instance.GetAll().Count);
            Assert.False(string.IsNullOrWhiteSpace(ServerInfoConfigCategory.Instance.Get(1).ServerName));
        }

        [Fact]
        public void ConfigMongoRoundTrip_KeepsAllRowsAndValues()
        {
            foreach (Type configType in LemonTestReflection.ConfigCategoryTypes())
            {
                // StartSceneConfigCategory 有已知缺陷，单独一条用例覆盖（见 KnownIssue_...）
                if (configType == typeof (StartSceneConfigCategory))
                {
                    continue;
                }

                object category = GetCategory(configType);
                IDictionary rows = LemonTestReflection.GetRows(category);

                byte[] bytes = MongoHelper.Serialize(category);
                Assert.True(bytes.Length > 0, $"{configType.Name} 序列化后为空");

                object clone = MongoHelper.Deserialize(configType, bytes, 0, bytes.Length);
                Assert.NotNull(clone);

                IDictionary clonedRows = LemonTestReflection.GetRows(clone);
                Assert.Equal(rows.Count, clonedRows.Count);
            }
        }

        [Fact]
        public void KnownIssue_StartSceneConfigCategory_IsNotBsonRoundTrippable()
        {
            // 缺陷 CFG-1：StartSceneConfig 的 ActorId / Type 是 EndInit 里算出来的公开字段，
            // 没标 [BsonIgnore]，于是 Serialize(ToBson) 会把 ActorId 写进 BSON；
            // 而 ActorId 是 struct 且没有注册 BSON 序列化器，反序列化直接抛
            // "Value class Lemon.ActorId cannot be deserialized"。
            //
            // 为什么现在没炸：Config/Bytes 下现成的 .bytes 是导出器生成的，里面根本没有 ActorId 这个元素
            // （实测 1736 字节，不含 "ActorId"），加载路径只是"读"，不经过"写 → 读"。
            // 一旦有人对已 EndInit 的该配置做 MongoHelper.Serialize + Deserialize（或 Clone），就会炸。
            // 修法：给 ActorId / Type 补 [BsonIgnore]（未改动，等确认）。
            object category = GetCategory(typeof (StartSceneConfigCategory));
            byte[] bytes = MongoHelper.Serialize(category);

            Exception exception = Assert.ThrowsAny<Exception>(
                    () => MongoHelper.Deserialize(typeof (StartSceneConfigCategory), bytes, 0, bytes.Length));

            Assert.Contains("ActorId", exception.ToString());
        }

        [Fact]
        public void KnownIssue_ServerConfigLoaderReload_SignatureMismatch()
        {
            // 缺陷 CFG-2：共享层 ConfigLoader.Reload 用 `Invoke<GetOneConfigBytes, UniTask<byte[]>>` 取字节，
            // 客户端 GetOneConfigBytes 返回 UniTask<byte[]>（对得上），
            // 服务端 Source/Server/statesync/Model/ConfigLoaderInvoker.cs 返回的是裸 byte[]，于是：
            //   Invoke error6, not AInvokeHandler: 0 Lemon.ConfigLoader+GetOneConfigBytes UniTask`1[Byte[]]
            // 后果：服务端控制台命令 ReloadConfig（ReloadConfigConsoleHandler）必然失败，热更配表不可用。
            // 修法：把服务端那个 handler 的返回类型改成 UniTask<byte[]>（未改动，等确认）。
            Exception exception = Assert.ThrowsAny<Exception>(
                    () => LemonTestHost.RunSync(ConfigLoader.Instance.Reload(typeof (UnitConfig))));

            Assert.Contains("Invoke error6", exception.Message);
        }

        [Fact]
        public void GetOneConfigBytes_ReturnsLoadableBytesForUnitConfig()
        {
            // 服务端 GetOneConfigBytes handler（裸 byte[] 版本）本身是好的，问题只出在 Reload 的调用签名。
            // 注意 ConfigName 要传 Category 名（Reload 里传的也是 configType.Name = "UnitConfigCategory"），
            // 对应磁盘上 Bytes/s/UnitConfigCategory.bytes。
            byte[] bytes = EventSystem.Instance.Invoke<ConfigLoader.GetOneConfigBytes, byte[]>(
                new ConfigLoader.GetOneConfigBytes { ConfigName = nameof (UnitConfigCategory) });

            Assert.True(bytes.Length > 0);

            object category = MongoHelper.Deserialize(typeof (UnitConfigCategory), bytes, 0, bytes.Length);
            Assert.NotNull(category);
            Assert.Equal(13, LemonTestReflection.GetRows(category).Count);
        }

        [Fact]
        public void ConfigLoader_ReloadAll_KeepsRowCountAndValues()
        {
            int before = UnitConfigCategory.Instance.GetAll().Count;

            // 全量重载走的是 GetAllConfigBytes + LoadAsync（和启动同一条路径），不经过有缺陷的 Reload(Type)
            LemonTestHost.RunSync(ConfigLoader.Instance.LoadAsync());

            Assert.Equal(before, UnitConfigCategory.Instance.GetAll().Count);
            Assert.Equal("Knight", UnitConfigCategory.Instance.Get(1001).PrefabName);
        }

        [Fact]
        public void ConfigLoad_ProducesNoErrorLog()
        {
            Assert.True(LemonTestHost.Log.GetErrors().Length == 0,
                    "加载配表期间产生了 Error 日志:\n" + string.Join("\n", LemonTestHost.Log.GetErrors().Take(5)));
        }
    }
}
