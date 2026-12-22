namespace ET.Server
{
    public class ChatInfoUnit:Entity,IAwake,IDestroy
    {
        public long GateSessionId;
        public string Name;
    }
}