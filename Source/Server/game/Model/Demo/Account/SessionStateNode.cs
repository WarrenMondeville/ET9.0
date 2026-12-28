namespace Lemon.Server
{
    public enum SessionState
    {
        Normal,
        Game,
    }
    public class SessionStateNode:Entity
    {
        public SessionState State{ get; set; }
    }
}