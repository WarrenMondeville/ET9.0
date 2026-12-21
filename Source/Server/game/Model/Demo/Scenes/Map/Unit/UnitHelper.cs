using System.Collections.Generic;
using Unity.Mathematics;

namespace ET.Server
{
    public static partial class UnitHelper
    {

        public static async ETTask<(bool, Unit)> LoadUnit(Player player)
        {
            GateMapComponent gateMapComponent = player.AddComponent<GateMapComponent>();

            // 在Gate上动态创建一个Map Scene，把Unit从DB中加载放进来，然后传送到真正的Map中，这样登陆跟传送的逻辑就完全一样了
            gateMapComponent.Scene = await GateMapFactory.Create(gateMapComponent, player.Id, IdGenerater.Instance.GenerateInstanceId(), "GateMap");

            Unit unit = await UnitCacheHelper.GetUnitCache(gateMapComponent.Scene, player.UnitId);
            bool isNewUnit = unit == null;
            if (isNewUnit)
            {
                unit = UnitFactory.Create(gateMapComponent.Scene, player.UnitId, UnitType.Player);

                DBComponent dbComponent = player.Root().GetComponent<DBManagerComponent>().GetZoneDB(player.Zone());
                List<RoleInfo> roleInfos = await dbComponent.Query<RoleInfo>(d => d.Id == player.UnitId);
                if (roleInfos != null && roleInfos.Count > 0)
                {
                    unit.AddChild(roleInfos[0]);
                }

                UnitCacheHelper.AddOrUpdateUnitAllCache(unit);
            }

            return (isNewUnit, unit);
        }

        public static async ETTask InitUnit(Unit unit, bool isNewPlayer)
        {
            await ETTask.CompletedTask;
        }
    }
}
