using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using Unity.Mathematics;

namespace Lemon.Server
{
    public static partial class UnitHelper
    {

        public static async UniTask<(bool, Unit)> LoadUnit(Player player)
        {
            GateMapNode gateMapNode = player.AddNode<GateMapNode>();

            // 在Gate上动态创建一个Map Scene，把Unit从DB中加载放进来，然后传送到真正的Map中，这样登陆跟传送的逻辑就完全一样了
            gateMapNode.Scene = await GateMapFactory.Create(gateMapNode, player.Id, IdGenerater.Instance.GenerateInstanceId(), "GateMap");

            Unit unit = await UnitCacheHelper.GetUnitCache(gateMapNode.Scene, player.UnitId);
            bool isNewUnit = unit == null;
            if (isNewUnit)
            {
                unit = UnitFactory.Create(gateMapNode.Scene, player.UnitId, UnitType.Player);

                DBNode dbNode = player.Root().GetNode<DBManagerNode>().GetZoneDB(player.Zone());
                List<RoleInfo> roleInfos = await dbNode.Query<RoleInfo>(d => d.Id == player.UnitId);
                if (roleInfos != null && roleInfos.Count > 0)
                {
                    unit.AddChild(roleInfos[0]);
                }

                UnitCacheHelper.AddOrUpdateUnitAllCache(unit);
            }

            return (isNewUnit, unit);
        }

        public static async UniTask InitUnit(Unit unit, bool isNewPlayer)
        {
            await UniTask.CompletedTask;
        }
    }
}
