using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    /// <summary>
    /// 匹配场景向地图场景申请一个房间（房间跑在独立的 RoomRoot 纤程里）。
    /// </summary>
    [MessageHandler(SceneType.LSMap)]
    public class Match2Map_GetRoomHandler: MessageHandler<Scene, Match2Map_GetRoom, Map2Match_GetRoom>
    {
        protected override async UniTask Run(Scene root, Match2Map_GetRoom request, Map2Match_GetRoom response)
        {
            Scene rootScene = root;
            EntityRef<Scene> rootRef = rootScene;

            int fiberId = await FiberManager.Instance.Create(SchedulerType.ThreadPool, rootScene.Zone(), SceneType.LSRoomRoot, "LSRoomRoot");
            ActorId roomRootActorId = new(rootScene.Fiber.Process, fiberId);

            // 发送消息给房间纤程，初始化
            RoomManager2Room_Init roomManager2RoomInit = RoomManager2Room_Init.Create();
            roomManager2RoomInit.PlayerIds.AddRange(request.PlayerIds);
            rootScene = rootRef;
            await rootScene.GetNode<MessageSender>().Call(roomRootActorId, roomManager2RoomInit);

            response.ActorId = roomRootActorId;
            await UniTask.CompletedTask;
        }
    }
}
