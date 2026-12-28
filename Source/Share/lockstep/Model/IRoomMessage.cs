namespace Lemon
{
    /// <summary>
    /// 房间消息：Gate 收到后会把 PlayerId 填成玩家 id，再转发到房间（RoomRoot）纤程。
    /// </summary>
    public interface IRoomMessage: IMessage
    {
        long PlayerId { get; set; }
    }
}
