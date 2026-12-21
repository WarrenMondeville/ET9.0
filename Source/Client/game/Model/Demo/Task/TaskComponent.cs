using System.Collections.Generic;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif

namespace ET
{
    //[ChildType(typeof (TaskInfo))]
    [ComponentOf(typeof(Scene))]
    public class TaskComponent: Entity, IAwake, IDestroy
#if SERVER
            , IDeserialize, IUnitCache, ITransfer
#endif
    {
#if SERVER
        [BsonIgnore]
#endif
        public SortedDictionary<int, EntityRef<TaskInfo>> TaskInfoDic = new SortedDictionary<int, EntityRef<TaskInfo>>();

#if !SERVER
        public List<EntityRef<TaskInfo>> TaskInfoList = new List<EntityRef<TaskInfo>>();
#endif

#if SERVER
        [BsonIgnore]
        public HashSet<int> CurrentTaskSet = new HashSet<int>();
#endif

#if SERVER
        [BsonIgnore]
        public M2C_UpdateTaskInfo M2CUpdateTaskInfo = M2C_UpdateTaskInfo.Create();
#endif
    }
}
