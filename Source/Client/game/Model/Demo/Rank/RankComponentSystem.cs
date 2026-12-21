namespace ET.Client
{
    [FriendOf(typeof (RankComponent))]
    public static class RankComponentSystem
    {
        public static void ClearAll(this RankComponent self)
        {
            foreach (EntityRef<RankInfo> infoRef in self.RankInfos)
            {
                infoRef.Entity?.Dispose();
            }

            self.RankInfos.Clear();
        }

        public static void Add(this RankComponent self,RankInfoProto rankInfoProto)
        {
            var rankInfo = self.AddChild<RankInfo>(true);//  new RankInfo();
            rankInfo.FromMessage(rankInfoProto);
            self.RankInfos.Add(rankInfo);
        }

        public static int GetRankCount(this RankComponent self)
        {
            return self.RankInfos.Count;
        }
        
        public static RankInfo GetRankInfoByIndex(this RankComponent self,int index)
        {
            if (index<0||index>=self.RankInfos.Count)
            {
                return null;
            }
            return self.RankInfos[index].Entity;
        }

        
    }
}
