using System.Collections.Generic;
using System.Linq;

namespace Lemon
{
    public partial class ForgeProductionConfigCategory
    {
        private List<ForgeProductionConfig> GetSortedConfigs()
        {
            return this.GetAll().Values.OrderBy(c => c.Id).ToList();
        }

        public int GetProductionConfigCount(int unitLevel)
        {
            int count = 0;
            foreach (ForgeProductionConfig config in this.GetSortedConfigs())
            {
                if (config.NeedLevel <= unitLevel)
                {
                    count++;
                }
            }
            return count;
        }

        public ForgeProductionConfig GetProductionByLevelIndex(int unitLevel, int index)
        {
            int tempIndex = 0;
            foreach (ForgeProductionConfig config in this.GetSortedConfigs())
            {
                if (config.NeedLevel <= unitLevel && index == tempIndex)
                {
                    return config;
                }
                if (config.NeedLevel <= unitLevel)
                {
                    tempIndex++;
                }
            }
            return null;
        }
    }

    public partial class PlayerNumericConfigCategory
    {
        private List<PlayerNumericConfig> GetShowConfigs()
        {
            return this.GetAll().Values.Where(c => c.Id < 3000).OrderBy(c => c.Id).ToList();
        }

        public int GetShowConfigCount()
        {
            return this.GetShowConfigs().Count;
        }

        public PlayerNumericConfig GetConfigByIndex(int index)
        {
            List<PlayerNumericConfig> configs = this.GetShowConfigs();
            if (index < 0 || index >= configs.Count)
            {
                Log.Error($"Get array Over Index Error :{index}");
                return null;
            }
            return configs[index];
        }
    }

    public partial class BattleLevelConfigCategory
    {
        public BattleLevelConfig GetConfigByIndex(int index)
        {
            List<BattleLevelConfig> configs = this.GetAll().Values.OrderBy(c => c.Id).ToList();
            if (index < 0 || index >= configs.Count)
            {
                Log.Error($"Get array Over Index Error :{index}");
                return null;
            }
            return configs[index];
        }
    }
}
