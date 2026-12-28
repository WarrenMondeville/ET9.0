using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    [MessageHandler(SceneType.LSRoomRoot)]
    public class G2Room_ReconnectHandler: MessageHandler<Scene, G2Room_Reconnect, Room2G_Reconnect>
    {
        protected override async UniTask Run(Scene root, G2Room_Reconnect request, Room2G_Reconnect response)
        {
            Room room = root.GetNode<Room>();
            response.StartTime = room.StartTime;
            LSUnitNode lsUnitNode = room.LSWorld.GetNode<LSUnitNode>();
            foreach (long playerId in room.PlayerIds)
            {
                LSUnit lsUnit = lsUnitNode.GetChild<LSUnit>(playerId);
                if (lsUnit == null)
                {
                    continue;
                }

                LockStepUnitInfo lockStepUnitInfo = LockStepUnitInfo.Create();
                lockStepUnitInfo.PlayerId = playerId;
                lockStepUnitInfo.Position = lsUnit.Position;
                lockStepUnitInfo.Rotation = lsUnit.Rotation;
                response.UnitInfos.Add(lockStepUnitInfo);
            }

            response.Frame = room.AuthorityFrame;
            await UniTask.CompletedTask;
        }
    }
}
