namespace ET.Server
{
    /// <summary>
    /// Gate 上记录玩家当前所在房间的 ActorId，收到 IRoomMessage / FrameMessage 时转发用。
    /// </summary>
    public partial class PlayerRoomComponent: Entity
    {
        public ActorId RoomActorId { get; set; }
    }
}
