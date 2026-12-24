namespace ET.Server
{
    /// <summary>
    /// 所有玩家切场景完成后，由房间统一下发 Room2C_Start 开始战斗。
    /// </summary>
    [MessageHandler(SceneType.LSRoomRoot)]
    public class C2Room_ChangeSceneFinishHandler: MessageHandler<Scene, C2Room_ChangeSceneFinish>
    {
        protected override async ETTask Run(Scene root, C2Room_ChangeSceneFinish message)
        {
            Room room = root.GetComponent<Room>();
            RoomServerComponent roomServerComponent = room.GetComponent<RoomServerComponent>();
            RoomPlayer roomPlayer = roomServerComponent.GetChild<RoomPlayer>(message.PlayerId);
            if (roomPlayer == null)
            {
                Log.Error($"C2Room_ChangeSceneFinish roomPlayer not found: {message.PlayerId}");
                return;
            }

            roomPlayer.Progress = 100;

            if (!roomServerComponent.IsAllPlayerProgress100())
            {
                return;
            }

            EntityRef<Room> roomRef = room;
            await room.Root().GetComponent<TimerComponent>().WaitAsync(1000);

            room = roomRef;
            Room2C_Start room2CStart = Room2C_Start.Create();
            room2CStart.StartTime = TimeInfo.Instance.ServerNow();

            roomServerComponent = room.GetComponent<RoomServerComponent>();
            foreach (RoomPlayer rp in roomServerComponent.Children.Values)
            {
                LockStepUnitInfo lockStepUnitInfo = LockStepUnitInfo.Create();
                lockStepUnitInfo.PlayerId = rp.Id;
                lockStepUnitInfo.Position = new TrueSync.TSVector(20, 0, -10);
                lockStepUnitInfo.Rotation = TrueSync.TSQuaternion.identity;
                room2CStart.UnitInfo.Add(lockStepUnitInfo);
            }

            room = roomRef;
            room.Init(room2CStart.UnitInfo, room2CStart.StartTime);

            room.AddComponent<LSServerUpdater>();

            RoomMessageHelper.BroadCast(room, room2CStart);
        }
    }
}
