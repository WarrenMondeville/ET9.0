using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Lemon.Server
{
    /// <summary>
    /// 房间纤程初始化：建 Room 与房间内的玩家列表，并创建服务端 LSWorld。
    /// </summary>
    [MessageHandler(SceneType.LSRoomRoot)]
    public class RoomManager2Room_InitHandler: MessageHandler<Scene, RoomManager2Room_Init, Room2RoomManager_Init>
    {
        protected override async UniTask Run(Scene root, RoomManager2Room_Init request, Room2RoomManager_Init response)
        {
            Room room = root.AddNode<Room>();
            room.Name = "Server";
            room.AddNode<RoomServerNode, List<long>>(request.PlayerIds);

            room.LSWorld = new LSWorld(SceneType.LSLockStepServer);
            await UniTask.CompletedTask;
        }
    }
}
