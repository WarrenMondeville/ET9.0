namespace Lemon.Server
{
    public partial class RoomPlayer: Entity
    {
        public int Progress { get; set; }

        public bool IsOnline { get; set; } = true;
    }
}
