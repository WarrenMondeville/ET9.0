using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Map)]
    public class G2M_RequestExitGameStateHandler:MessageLocationHandler<Unit,G2M_RequestExitGame,M2G_RequestExitGame>
    {
        protected override async UniTask Run(Unit unit, G2M_RequestExitGame request, M2G_RequestExitGame response)
        {
            //保存玩家数据到数据库,执行相关下线操作
            Log.Debug("开始下线保存玩家数据");
            unit.GetNode<UnitDBSAveNode>()?.SaveChange();

            
            //正式释放unit
            await unit.Root().GetNode<LocationProxyNode>().RemoveLocation(unit, LocationType.Unit);
            UnitNode unitNode = unit.Scene().GetNode<UnitNode>();
            unitNode.Remove(unit.Id);
        }
    }
}