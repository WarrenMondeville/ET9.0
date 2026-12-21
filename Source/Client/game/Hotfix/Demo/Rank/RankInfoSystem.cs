namespace ET.Client
{
    [FriendOf(typeof(RankInfo))]
    public static class RankInfoSystem
    {
        public static void FromMessage(this RankInfo self, RankInfoProto proto)
        {
            self.UnitId = proto.UnitId;
            self.Name = proto.Name;
            self.Count = proto.Count;
        }

        public static RankInfoProto ToMessage(this RankInfo self)
        {
            RankInfoProto proto = RankInfoProto.Create();

            proto.UnitId = self.UnitId;
            proto.Name = self.Name;
            proto.Count = self.Count;
            return proto;
        }
    }
}