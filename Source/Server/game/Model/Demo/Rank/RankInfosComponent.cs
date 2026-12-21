using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace ET.Server
{
    //[ChildType(typeof(RankInfo))]
    public class RankInfosComponent:Entity,IDestroy,IAwake
    {
        [BsonIgnore]//存库,
        public SortedList<RankInfo, long> SortedRankInfoList { get; set; } = new SortedList<RankInfo, long>(new RankInfoCompare());

        [BsonIgnore]
        public Dictionary<long, RankInfo> RankInfoDictionary { get; set; } = new Dictionary<long, RankInfo>();

    }
    
    [EnableClass]
    [FriendOf(typeof(RankInfo))]
    public class RankInfoCompare : IComparer<RankInfo>
    {
        public int Compare(RankInfo x, RankInfo y)
        {
            int result = y.Count - x.Count;

            if (result!= 0)
            {
                return result;
            }

            if (x.Id<y.Id)
            {
                return 1;
            }

            if (x.Id>y.Id)
            {
                return -1;
            }
            return 0;
        }
    }
}