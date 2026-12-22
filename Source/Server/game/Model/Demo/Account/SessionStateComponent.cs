namespace ET.Server
{
    public enum SessionState
    {
        Normal,
        Game,
    }
    public class SessionStateComponent:Entity
    {
        public SessionState State{ get; set; }
    }
}