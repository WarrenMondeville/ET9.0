using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace ET.ClientTests
{
    /// <summary>
    /// 客户端配表加载与数据体检。
    ///
    /// 客户端读的是 <c>Assets/Res/excel/Config/Bytes/c</c>（GlobalConfig.CodeMode = Client），
    /// 和服务端测试覆盖的 <c>Bytes/s</c> 不是同一份数据 —— 所以这里不是重复用例。
    ///
    /// 配表错位不会抛异常，只会静默算出错误数值（Get 到 null/config、索引越界返回 null，
    /// 装备按 EquipPosition 做字典 key 会直接错位），因此做的是"全表体检 + 关键行对值"。
    /// </summary>
    public class ClientConfigTests: ClientTestBase
    {
        [Test]
        public void GlobalConfig_CodeModeIsClient_SoLoaderReadsClientBytes()
        {
            GlobalConfig globalConfig = Resources.Load<GlobalConfig>("GlobalConfig");
            Assert.IsNotNull(globalConfig, "Assets/Resources/GlobalConfig.asset 缺失，客户端配表加载会 NRE");

            // 这条断言同时是"客户端测试读的是哪一份校验数据"的说明书：
            // CodeMode 改了，客户端就会去读 Bytes/s 或 Bytes/cs，下面的已知行断言要一起改。
            Assert.AreEqual(CodeMode.Client, globalConfig.CodeMode,
                    "客户端测试按 CodeMode=Client 读 Assets/Res/excel/Config/Bytes/c");
        }

        [Test]
        public void EveryConfigCategory_IsLoadedAsSingleton()
        {
            List<Type> configTypes = ClientTestReflection.ConfigCategoryTypes();
            Assert.Greater(configTypes.Count, 0, "客户端 ET.Model 里一个 [Config] 都没有？程序集选错了");

            List<string> missing = new();
            foreach (Type configType in configTypes)
            {
                if (ClientTestReflection.GetSingletonInstance(configType) == null)
                {
                    missing.Add(configType.Name);
                }
            }

            Assert.AreEqual(0, missing.Count,
                    "以下配置表未注册为单例（ConfigAttribute 没有对应 .bytes？）: " + string.Join(", ", missing));
        }

        [Test]
        public void EveryConfigRow_KeyEqualsId()
        {
            List<string> bad = new();

            foreach (Type configType in ClientTestReflection.ConfigCategoryTypes())
            {
                object category = ClientTestReflection.GetSingletonInstance(configType);
                Assert.IsNotNull(category, $"{configType.Name} 没有加载");

                IDictionary rows = ClientTestReflection.GetRows(category);
                Assert.IsNotNull(rows, $"{configType.Name}.GetAll() 返回 null");
                Assert.Greater(rows.Count, 0, $"{configType.Name} 一行都没有");

                foreach (DictionaryEntry entry in rows)
                {
                    if (entry.Value is not IConfig row)
                    {
                        bad.Add($"{configType.Name} 的行不是 IConfig: {entry.Value?.GetType().Name}");
                        continue;
                    }

                    if (Convert.ToInt32(entry.Key) != row.Id)
                    {
                        bad.Add($"{configType.Name} key={entry.Key} 但 Id={row.Id}");
                    }

                    if (row.Id <= 0)
                    {
                        bad.Add($"{configType.Name} 出现非法 Id={row.Id}");
                    }
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void LoadedRowCount_MatchesClientVariantBytes()
        {
            // 证明"加载用的是 Bytes/c 这一份"：把同一个 .bytes 直接反序列化一遍，行数必须一致。
            // 如果哪天 CodeMode 被改掉，这条会先炸，而不是让下面的已知值断言变得莫名其妙。
            int checkedTables = 0;

            foreach (Type configType in ClientTestReflection.ConfigCategoryTypes())
            {
                string path = $"Assets/Res/excel/Config/Bytes/c/{configType.Name}.bytes";
                if (!File.Exists(path))
                {
                    // StartConfig 系列按 StartConfig/Localhost 分目录，不在这条路径上
                    continue;
                }

                byte[] bytes = File.ReadAllBytes(path);
                object fresh = MongoHelper.Deserialize(configType, bytes, 0, bytes.Length);
                IDictionary freshRows = ClientTestReflection.GetRows(fresh);

                object loaded = ClientTestReflection.GetSingletonInstance(configType);
                IDictionary loadedRows = ClientTestReflection.GetRows(loaded);

                Assert.AreEqual(freshRows.Count, loadedRows.Count,
                        $"{configType.Name}: Bytes/c 里有 {freshRows.Count} 行，运行期只加载了 {loadedRows.Count} 行");
                checkedTables++;
            }

            Assert.Greater(checkedTables, 5, "一个普通配置表都没校验到，路径约定变了？");
        }

        [Test]
        public void UnitConfig_KnownRowsAreIntact()
        {
            // 期望值来自 Assets/Res/excel/Config/Json/c/UnitConfig.txt，改表后这里要同步
            Assert.AreEqual(13, UnitConfigCategory.Instance.GetAll().Count);

            UnitConfig player = UnitConfigCategory.Instance.Get(1001);
            Assert.AreEqual("Knight", player.PrefabName);
            Assert.AreEqual(1, player.Type, "1001 应该是玩家（Type=1）");
            Assert.AreEqual(0, player.MaxHP, "玩家血量走 Numeric，不在 UnitConfig 里");
            Assert.AreEqual(0, player.DamageValue);

            UnitConfig monster = UnitConfigCategory.Instance.Get(1013);
            Assert.AreEqual(2, monster.Type, "1013 应该是怪物（Type=2）");
            Assert.AreEqual(1200, monster.MaxHP);
            Assert.AreEqual(120, monster.DamageValue);
        }

        [Test]
        public void ItemConfig_KnownRowsAreIntact()
        {
            Assert.AreEqual(17, ItemConfigCategory.Instance.GetAll().Count);

            ItemConfig weapon = ItemConfigCategory.Instance.Get(1001);
            Assert.AreEqual(0, weapon.Type, "1001 是武器（ItemType.Weapon）");
            Assert.AreEqual(5, weapon.EquipPosition, "1001 装备位是 Weapon(5)");
            Assert.AreEqual("Axe", weapon.Icon);

            ItemConfig shield = ItemConfigCategory.Instance.Get(1016);
            Assert.AreEqual(3, shield.Type, "1016 是道具（ItemType.Prop）");
            Assert.AreEqual(6, shield.EquipPosition, "1016 装备位是 Shield(6)");
            Assert.AreEqual(99, shield.MaxSumCount);
        }

        [Test]
        public void ItemConfig_EquipPositionAndTypeAreInEnumRange()
        {
            // EquipmentsComponent 直接拿 item.Config.EquipPosition 做字典 key、ItemHelper 按 Config.Type 分组，
            // 配表里出现 7 / -1 之类的值不会报错，只会让装备栏静默错位。
            List<string> bad = new();
            foreach (ItemConfig config in ItemConfigCategory.Instance.GetAll().Values)
            {
                if (!Enum.IsDefined(typeof (EquipPosition), config.EquipPosition))
                {
                    bad.Add($"ItemConfig {config.Id} EquipPosition={config.EquipPosition} 不是合法的 EquipPosition");
                }

                if (!Enum.IsDefined(typeof (ItemType), config.Type))
                {
                    bad.Add($"ItemConfig {config.Id} Type={config.Type} 不是合法的 ItemType");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void TaskConfig_ActionTypesResolveToTaskActionConfig()
        {
            // TaskInfo.UpdateProgress 会用 TaskConfig.Type 去 TaskActionConfigCategory 里 Get，
            // 配错就是运行期 KeyNotFound（而不是启动期报错）。
            List<string> bad = new();

            foreach (TaskConfig config in TaskConfigCategory.Instance.GetAll().Values)
            {
                if (!TaskActionConfigCategory.Instance.Contain(config.Type))
                {
                    bad.Add($"TaskConfig {config.Id} Type={config.Type} 在 TaskActionConfig 里不存在");
                    continue;
                }

                TaskActionConfig actionConfig = TaskActionConfigCategory.Instance.Get(config.Type);
                if (!Enum.IsDefined(typeof (TaskProgressType), actionConfig.Type))
                {
                    bad.Add($"TaskActionConfig {actionConfig.Id} Type={actionConfig.Type} 不是合法的 TaskProgressType");
                }

                if (config.TaskTargetCount <= 0)
                {
                    bad.Add($"TaskConfig {config.Id} TaskTargetCount={config.TaskTargetCount} 非正数，任务永远做不完");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void TaskConfig_KnownProgressSemantics()
        {
            // 客户端最常踩的坑：Type=1 是"覆盖式进度"（TaskActionConfig 1 → TaskProgressType.Update），
            // Type=2/3 才是"累加"。用最小/最大 Id 各取一条钉住这个口径。
            Assert.AreEqual(37, TaskConfigCategory.Instance.GetAll().Count);

            TaskConfig overwrite = TaskConfigCategory.Instance.Get(1);
            Assert.AreEqual(1, overwrite.Type);
            Assert.AreEqual(2, overwrite.TaskTargetCount);
            Assert.AreEqual((int) TaskProgressType.Update, TaskActionConfigCategory.Instance.Get(overwrite.Type).Type);

            TaskConfig add = TaskConfigCategory.Instance.Get(1001);
            Assert.AreEqual(2, add.Type);
            Assert.AreEqual(1, add.TaskTargetCount);
            Assert.AreEqual((int) TaskProgressType.Add, TaskActionConfigCategory.Instance.Get(add.Type).Type);
        }

        [Test]
        public void ForgeProductionConfig_CrossReferencesExist()
        {
            // ForgeHelper.StartProduction 会拿 ConsumId 当 NumericType 查我的单位数值、
            // 拿 ItemConfigId 当产出物；两条引用断了就是运行期静默 0。
            List<string> bad = new();

            foreach (ForgeProductionConfig config in ForgeProductionConfigCategory.Instance.GetAll().Values)
            {
                if (!ItemConfigCategory.Instance.Contain(config.ItemConfigId))
                {
                    bad.Add($"ForgeProductionConfig {config.Id} ItemConfigId={config.ItemConfigId} 不存在");
                }

                if (!PlayerNumericConfigCategory.Instance.Contain(config.ConsumId))
                {
                    bad.Add($"ForgeProductionConfig {config.Id} ConsumId={config.ConsumId} 在 PlayerNumericConfig 里不存在");
                }

                if (config.ConsumeCount <= 0)
                {
                    bad.Add($"ForgeProductionConfig {config.Id} ConsumeCount={config.ConsumeCount} 非正数");
                }

                if (config.ProductionTime <= 0)
                {
                    bad.Add($"ForgeProductionConfig {config.Id} ProductionTime={config.ProductionTime} 非正数");
                }
            }

            Assert.AreEqual(0, bad.Count, string.Join("\n", bad));
        }

        [Test]
        public void ServerInfoConfig_HasTwoLocalizedServers()
        {
            // 下发给客户端区服列表，字段缺失会导致登录界面空白
            Assert.AreEqual(2, ServerInfoConfigCategory.Instance.GetAll().Count);
            Assert.IsFalse(string.IsNullOrWhiteSpace(ServerInfoConfigCategory.Instance.Get(1).ServerName));
            Assert.IsFalse(string.IsNullOrWhiteSpace(ServerInfoConfigCategory.Instance.Get(2).ServerName));
        }

        [Test]
        public void ConfigCategory_GetMissingId_ThrowsWithTableName()
        {
            Exception exception = Assert.Throws<Exception>(() => UnitConfigCategory.Instance.Get(999999));
            Assert.IsTrue(exception.Message.Contains("UnitConfig"), "报错信息里必须带表名，否则线上查不到是哪张表：" + exception.Message);
        }

        [Test]
        public void ForgeProductionPartials_FilterByNeedLevel()
        {
            // 客户端 ConfigPartials 的扩展（不是生成的）：按等级过滤 + 按等级内序号取
            Assert.AreEqual(2, ForgeProductionConfigCategory.Instance.GetAll().Count);

            Assert.AreEqual(0, ForgeProductionConfigCategory.Instance.GetProductionConfigCount(0), "0 级一个配方都不该解锁");
            Assert.AreEqual(1, ForgeProductionConfigCategory.Instance.GetProductionConfigCount(1));
            Assert.AreEqual(2, ForgeProductionConfigCategory.Instance.GetProductionConfigCount(2));
            Assert.AreEqual(2, ForgeProductionConfigCategory.Instance.GetProductionConfigCount(99), "高等级不会解锁更多（只有 2 行）");

            Assert.AreEqual(1, ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(2, 0).Id);
            Assert.AreEqual(2, ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(2, 1).Id);
            Assert.IsNull(ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(2, 2), "越界必须返回 null 而不是抛异常");
            Assert.IsNull(ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(0, 0), "等级不够必须返回 null");
        }

        [Test]
        public void PlayerNumericPartials_ShowListExcludesStats()
        {
            // GetShowConfigs 的口径：Id < 3000 才是"展示用"属性，3000+ 是内部数值
            int total = PlayerNumericConfigCategory.Instance.GetAll().Count;
            int show = PlayerNumericConfigCategory.Instance.GetShowConfigCount();

            Assert.Greater(total, show, "3000+ 的内部数值也应该在表里");
            Assert.AreEqual(9, show, "展示用属性应为 1011~1019 共 9 条");

            foreach (PlayerNumericConfig config in PlayerNumericConfigCategory.Instance.GetAll().Values)
            {
                if (config.isNeedShow == 1)
                {
                    Assert.Less(config.Id, 3000, $"PlayerNumericConfig {config.Id} 标了 isNeedShow 却被展示列表过滤掉了");
                }
            }
        }

        [Test]
        public void PlayerNumericPartials_GetConfigByIndex_OutOfRange_LogsErrorAndReturnsNull()
        {
            Assert.AreEqual(1011, PlayerNumericConfigCategory.Instance.GetConfigByIndex(0).Id);

            Assert.IsNull(PlayerNumericConfigCategory.Instance.GetConfigByIndex(-1));
            Assert.IsNull(PlayerNumericConfigCategory.Instance.GetConfigByIndex(9999));
            AssertErrorLogContains("Get array Over Index Error", "越界取展示属性");
        }

        [Test]
        public void BattleLevelPartials_GetConfigByIndex_OutOfRange_LogsErrorAndReturnsNull()
        {
            int count = BattleLevelConfigCategory.Instance.GetAll().Count;
            Assert.Greater(count, 0, "BattleLevelConfig 一行都没有");

            Assert.IsNotNull(BattleLevelConfigCategory.Instance.GetConfigByIndex(0));
            Assert.IsNull(BattleLevelConfigCategory.Instance.GetConfigByIndex(count), "刚好越界也必须返回 null");
            AssertErrorLogContains("Get array Over Index Error", "越界取关卡配置");
        }

        [Test]
        public void ConfigLoad_ProducesNoErrorLog()
        {
            // 配表在宿主初始化时已加载完；这里断言"加载过程本身没打 Error"
            AssertNoErrorLog("加载客户端配表");
        }
    }
}
