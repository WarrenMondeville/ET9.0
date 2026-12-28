using System.Collections.Generic;

namespace Lemon
{
    public partial class StartSceneConfigCategory
    {
        public StartSceneConfig LoginCenterConfig => this.GetBySceneName(1, "LoginCenter");

        public StartSceneConfig GetUnitCacheConfig(long unitId)
        {
            List<StartSceneConfig> configs = this.GetBySceneType(1, SceneType.UnitCache);
            return configs[(int)(unitId % configs.Count)];
        }
    }
}
