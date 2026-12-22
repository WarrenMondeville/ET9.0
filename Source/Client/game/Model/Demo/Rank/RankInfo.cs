namespace ET.Client
{
    [EnableMethod]
    [ChildOf(typeof(RankComponent))]
    public partial class RankInfo:Entity,IAwake,IDestroy
    {
        public long UnitId;
        public string Name;
        public int Count;

        public void FromMessage(RankInfoProto proto)
        {
            this.UnitId = proto.UnitId;
            this.Name = proto.Name;
            this.Count = proto.Count;
        }

        public RankInfoProto ToMessage()
        {
            RankInfoProto proto = RankInfoProto.Create();

            proto.UnitId = this.UnitId;
            proto.Name = this.Name;
            proto.Count = this.Count;
            return proto;
        }
    }
}