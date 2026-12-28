using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    public static partial class LSSceneChangeHelper
    {
        // 场景切换协程
        public static async UniTask SceneChangeTo(Scene root, string sceneName, long sceneInstanceId)
        {
            EntityRef<Scene> rootRef = root;
            root.RemoveNode<Room>();

            Room room = root.AddNodeWithId<Room>(sceneInstanceId);
            room.Name = sceneName;

            EntityRef<Room> roomRef = room;

            // 等待表现层订阅的事件完成
            await EventSystem.Instance.PublishAsync(root, new LSSceneChangeStart() { Room = room });

            root = rootRef;
            root.GetNode<ClientSenderNode>().Send(C2Room_ChangeSceneFinish.Create());

            // 等待 Room2C_Start 消息
            Wait_Room2C_Start waitRoom2CStart = await root.GetNode<ObjectWait>().Wait<Wait_Room2C_Start>();

            room = roomRef;
            room.LSWorld = new LSWorld(SceneType.LSLockStepClient);
            room.Init(waitRoom2CStart.Message.UnitInfo, waitRoom2CStart.Message.StartTime);

            room.AddNode<LSClientUpdater>();

            root = rootRef;
            // 这个事件中可以订阅取消 loading
            EventSystem.Instance.Publish(root, new LSSceneInitFinish());
        }

        // 回放
        public static async UniTask SceneChangeToReplay(Scene root, Replay replay)
        {
            root.RemoveNode<Room>();

            Room room = root.AddNode<Room>();
            room.Name = "Map1";
            room.IsReplay = true;
            room.Replay = replay;
            room.LSWorld = new LSWorld(SceneType.LSLockStepClient);
            room.Init(replay.UnitInfos, TimeInfo.Instance.ServerNow());

            EntityRef<Scene> rootRef = root;
            EntityRef<Room> roomRef = room;
            // 等待表现层订阅的事件完成
            await EventSystem.Instance.PublishAsync(root, new LSSceneChangeStart() { Room = room });

            room = roomRef;
            room.AddNode<LSReplayUpdater>();
            // 这个事件中可以订阅取消 loading
            root = rootRef;
            EventSystem.Instance.Publish(root, new LSSceneInitFinish());
        }

        // 断线重连
        public static async UniTask SceneChangeToReconnect(Scene root, G2C_Reconnect message)
        {
            root.RemoveNode<Room>();

            Room room = root.AddNode<Room>();
            room.Name = "Map1";

            room.LSWorld = new LSWorld(SceneType.LSLockStepClient);
            room.Init(message.UnitInfos, message.StartTime, message.Frame);

            EntityRef<Room> roomRef = room;
            EntityRef<Scene> rootRef = root;
            // 等待表现层订阅的事件完成
            await EventSystem.Instance.PublishAsync(root, new LSSceneChangeStart() { Room = room });

            room = roomRef;
            room.AddNode<LSClientUpdater>();
            // 这个事件中可以订阅取消 loading
            root = rootRef;
            EventSystem.Instance.Publish(root, new LSSceneInitFinish());
        }
    }
}
