using System.Collections.Generic;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class RankComponent:Entity,IAwake,IDestroy
    {
        public List<EntityRef<RankInfo>> RankInfos = new List<EntityRef<RankInfo>>(100);

        public void ClearAll()
        {
            foreach (EntityRef<RankInfo> infoRef in this.RankInfos)
            {
                infoRef.Entity?.Dispose();
            }

            this.RankInfos.Clear();
        }

        public void Add(RankInfoProto rankInfoProto)
        {
            var rankInfo = this.AddChild<RankInfo>(true);//  new RankInfo();
            rankInfo.FromMessage(rankInfoProto);
            this.RankInfos.Add(rankInfo);
        }

        public int GetRankCount()
        {
            return this.RankInfos.Count;
        }

        public RankInfo GetRankInfoByIndex(int index)
        {
            if (index<0||index>=this.RankInfos.Count)
            {
                return null;
            }
            return this.RankInfos[index].Entity;
        }
    }
}
