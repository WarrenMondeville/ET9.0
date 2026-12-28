using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    /// <summary>
    /// 所有玩家切场景完成后，由房间统一下发 Room2C_Start 开始战斗。
    /// </summary>
    [MessageHandler(SceneType.LSRoomRoot)]
    public class C2Room_ChangeSceneFinishHandler: MessageHandler<Scene, C2Room_ChangeSceneFinish>
    {
        protected override async UniTask Run(Scene root, C2Room_ChangeSceneFinish message)
        {
            Room room = root.GetNode<Room>();
            RoomServerNode roomServerNode = room.GetNode<RoomServerNode>();
            RoomPlayer roomPlayer = roomServerNode.GetChild<RoomPlayer>(message.PlayerId);
            if (roomPlayer == null)
            {
                Log.Error($"C2Room_ChangeSceneFinish roomPlayer not found: {message.PlayerId}");
                return;
            }

            roomPlayer.Progress = 100;

            if (!roomServerNode.IsAllPlayerProgress100())
            {
                return;
            }

            EntityRef<Room> roomRef = room;
            await room.Root().GetNode<TimerNode>().WaitAsync(1000);

            room = roomRef;
            Room2C_Start room2CStart = Room2C_Start.Create();
            room2CStart.StartTime = TimeInfo.Instance.ServerNow();

            roomServerNode = room.GetNode<RoomServerNode>();
            foreach (RoomPlayer rp in roomServerNode.Children.Values)
            {
                LockStepUnitInfo lockStepUnitInfo = LockStepUnitInfo.Create();
                lockStepUnitInfo.PlayerId = rp.Id;
                lockStepUnitInfo.Position = new TrueSync.TSVector(20, 0, -10);
                lockStepUnitInfo.Rotation = TrueSync.TSQuaternion.identity;
                room2CStart.UnitInfo.Add(lockStepUnitInfo);
            }

            room = roomRef;
            room.Init(room2CStart.UnitInfo, room2CStart.StartTime);

            room.AddNode<LSServerUpdater>();

            RoomMessageHelper.BroadCast(room, room2CStart);
        }
    }
}
