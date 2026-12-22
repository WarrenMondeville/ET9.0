using System.Collections.Generic;
using System.Linq;
using ET.EventType;
using ET.Client;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif

namespace ET
{
    //[ChildType(typeof (TaskInfo))]
    [EnableMethod]
    [FriendOf(typeof(ET.TaskComponent))]
    [FriendOf(typeof(ET.TaskInfo))]
    [ComponentOf(typeof(Scene))]
    public partial class TaskComponent: Entity, IAwake, IDestroy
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

        private void Awake()
        {
    //self.TaskInfoDic = new SortedDictionary<int, TaskInfo>();
        }

        public int GetTaskInfoCount()
        {
    this.TaskInfoList = this.TaskInfoDic.Values
            .Where(a => a.Entity.TaskState != (int) TaskState.Recieved)
            .OrderByDescending(a => a.Entity.TaskState)
            .ToList();
    return this.TaskInfoList.Count;
        }

        public TaskInfo GetTaskInfoByIndex(int index)
        {
    if (index < 0 || index >= this.TaskInfoList.Count)
    {
        return null;
    }

    return this.TaskInfoList[index].Entity;
        }

        public TaskInfo GetTaskInfoById(int Id)
        {
    this.TaskInfoDic.TryGetValue(Id, out EntityRef<TaskInfo> info);
    return info.Entity;
        }

        public bool IsExistTaskComplete()
        {
    foreach (EntityRef<TaskInfo> taskInfoRef in this.TaskInfoDic.Values)
    {
        TaskInfo taskInfo = taskInfoRef.Entity;
        if (taskInfo.IsTaskState(TaskState.Complete))
        {
            return true;
        }
    }

    return false;
        }

        public void AddOrUpdateTaskInfo(TaskInfoProto proto)
        {
    TaskInfo taskInfo = this.GetTaskInfoById(proto.ConfigId);
    if (taskInfo == null)
    {
        taskInfo = this.AddChild<TaskInfo>();
        this.TaskInfoDic.Add(proto.ConfigId, taskInfo);
    }

    taskInfo.FromMessage(proto);
    EventSystem.Instance.Publish(this.Root(),new UpdateTaskInfo() { ClientScene = this.Root() });
        }

        public class TaskComponent_AwakeSystem: AwakeSystem<TaskComponent>
        {
            protected override void Awake(TaskComponent self)
            {
                self.Awake();
            }
        }

    }
}
