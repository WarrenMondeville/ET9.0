using System;
using System.Collections.Generic;
using System.Linq;
using ET;
using ET.Tests.Infrastructure;
using Xunit;

namespace ET.Tests
{
    /// <summary>
    /// 启动配置（StartConfig/Localhost）。
    ///
    /// 服务端按 StartConfig 拉纤程、算进程号/端口；配错的表现是"某个场景起不来"或"进程号取不到"，
    /// 而 EntryEvent2_InitServer 里那些异常会被 Log.Error 吞掉，所以这里把索引和映射都断言一遍。
    /// </summary>
    public class StartConfigTests
    {
        public StartConfigTests()
        {
            EtTestHost.EnsureInitialized();
            EtTestHost.ClearLog();
        }

        [Fact]
        public void StartProcessConfig_HasCurrentProcess()
        {
            StartProcessConfig process = StartProcessConfigCategory.Instance.Get(Options.Instance.Process);

            Assert.NotNull(process);
            Assert.Equal(1, process.MachineId);
            Assert.Equal(20001, process.Port);
        }

        [Fact]
        public void StartMachineConfig_HasCurrentMachine()
        {
            StartProcessConfig process = StartProcessConfigCategory.Instance.Get(Options.Instance.Process);
            StartMachineConfig machine = StartMachineConfigCategory.Instance.Get(process.MachineId);

            Assert.NotNull(machine);
            Assert.False(string.IsNullOrWhiteSpace(machine.OuterIP));
        }

        [Fact]
        public void StartSceneConfig_HasScenesForCurrentProcess()
        {
            List<StartSceneConfig> scenes = StartSceneConfigCategory.Instance.GetByProcess(Options.Instance.Process);

            Assert.NotEmpty(scenes);
            Assert.Equal(StartSceneConfigCategory.Instance.GetAll().Count, scenes.Count);
        }

        [Fact]
        public void EveryStartSceneConfig_SceneTypeNameResolves()
        {
            List<string> failures = new();

            foreach (StartSceneConfig config in StartSceneConfigCategory.Instance.GetAll().Values)
            {
                int sceneType;
                try
                {
                    sceneType = SceneTypeSingleton.Instance.GetSceneType(config.SceneType);
                }
                catch (Exception e)
                {
                    failures.Add($"{config.Name}: SceneType '{config.SceneType}' 解析失败（{e.Message}）");
                    continue;
                }

                if (sceneType == 0)
                {
                    failures.Add($"{config.Name}: SceneType '{config.SceneType}' 解析为 0");
                }
            }

            Assert.True(failures.Count == 0, string.Join("\n", failures));
        }

        [Fact]
        public void EveryStartSceneConfig_ActorIdMatchesProcessAndRowId()
        {
            // ActorId 由 EndInit 从 (Process, Id, 1) 算出来，选主/寻址全靠它，算错就投递不到消息
            foreach (StartSceneConfig config in StartSceneConfigCategory.Instance.GetAll().Values)
            {
                Assert.Equal(config.Process, config.ActorId.Process);
                Assert.Equal(config.Id, config.ActorId.Fiber);
                Assert.Equal(1, config.ActorId.InstanceId);
            }
        }

        [Fact]
        public void EveryStartSceneConfig_TypeMatchesSceneTypeName()
        {
            // Type 同样是 EndInit 算出来的（从 SceneType 字符串反查），路由与挂纤程都用它
            foreach (StartSceneConfig config in StartSceneConfigCategory.Instance.GetAll().Values)
            {
                Assert.Equal(SceneTypeSingleton.Instance.GetSceneType(config.SceneType), config.Type);
            }
        }

        [Fact]
        public void SceneNameIndex_ReturnsConfigByNameAndZone()
        {
            StartSceneConfig gate = StartSceneConfigCategory.Instance.GetBySceneName(1, "Gate1");

            Assert.NotNull(gate);
            Assert.Equal("Gate", gate.SceneType);
            Assert.Equal(30101, gate.Port);
        }

        [Fact]
        public void SceneTypeIndex_GroupsScenesByType()
        {
            int mapType = SceneTypeSingleton.Instance.GetSceneType("Map");
            List<StartSceneConfig> maps = StartSceneConfigCategory.Instance.GetBySceneType(1, mapType);

            // 期望值来自 Assets/Res/excel/Config/Json/s/StartConfig/Localhost/StartSceneConfig.txt：
            // Zone1 下 SceneType=Map 的有 Map1、Map2、Game 三个（Game 的 Name 叫 Game，类型是 Map）
            Assert.Equal(3, maps.Count);
            Assert.All(maps, config => Assert.Equal("Map", config.SceneType));
            Assert.Equal(new[] { "Map1", "Map2", "Game" }, maps.Select(config => config.Name).ToArray());
        }

        [Fact]
        public void ZoneConfig_ExistsForAllUsedZones()
        {
            HashSet<int> zones = StartSceneConfigCategory.Instance.GetAll().Values.Select(config => config.Zone).ToHashSet();
            Assert.NotEmpty(zones);

            foreach (int zone in zones)
            {
                Assert.True(StartZoneConfigCategory.Instance.Contain(zone), $"缺少 Zone {zone} 的 StartZoneConfig");
            }
        }
    }
}
