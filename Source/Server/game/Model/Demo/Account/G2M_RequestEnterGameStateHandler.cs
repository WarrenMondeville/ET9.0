using Cysharp.Threading.Tasks;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Map)]
    public class G2M_RequestEnterGameStateHandler:MessageLocationHandler<Unit,G2M_RequestEnterGameState,M2G_RequestEnterGameState>
    {
        protected override async UniTask Run(Unit unit, G2M_RequestEnterGameState request, M2G_RequestEnterGameState response)
        {
            // 顶号/快速重进：角色仍在当前地图，重新下发场景、自身单位与视野内单位给新客户端
            Scene unitScene = unit.Scene();

            M2C_StartSceneChange m2CStartSceneChange = M2C_StartSceneChange.Create();
            m2CStartSceneChange.SceneInstanceId = unitScene.InstanceId;
            m2CStartSceneChange.SceneName = unitScene.Name;
            MapMessageHelper.SendToClient(unit, m2CStartSceneChange);

            M2C_CreateMyUnit m2CCreateMyUnit = M2C_CreateMyUnit.Create();
            m2CCreateMyUnit.Unit = UnitHelper.CreateUnitInfo(unit);
            MapMessageHelper.SendToClient(unit, m2CCreateMyUnit);

            AOIEntity aoiEntity = unit.GetNode<AOIEntity>();
            if (aoiEntity != null)
            {
                foreach (AOIEntity see in aoiEntity.GetSeeUnits().Values)
                {
                    if (see == null || see.Id == aoiEntity.Id)
                    {
                        continue;
                    }

                    Unit otherUnit = see.GetParent<Unit>();
                    if (otherUnit == null)
                    {
                        continue;
                    }

                    MapMessageHelper.NoticeUnitAdd(unit, otherUnit);
                }
            }

            await UniTask.CompletedTask;
        }
    }
}