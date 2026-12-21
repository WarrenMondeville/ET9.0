using System.Collections.Generic;
using System.Linq;
using ET.EventType;

namespace ET.Client
{
    [FriendOf(typeof(TaskComponent))]
    public class TaskComponentAwakeSystem: AwakeSystem<TaskComponent>
    {
        protected override void Awake(TaskComponent self)
        {
            //self.TaskInfoDic = new SortedDictionary<int, TaskInfo>();
        }
    }
    
    
    [FriendOf(typeof (ET.TaskComponent))]
    [FriendOf(typeof (ET.TaskInfo))]
    public static class TaskComponentSystem
    {
        public static int GetTaskInfoCount(this TaskComponent self)
        {
            self.TaskInfoList = self.TaskInfoDic.Values
                    .Where(a => a.Entity.TaskState != (int) TaskState.Recieved)
                    .OrderByDescending(a => a.Entity.TaskState)
                    .ToList();
            return self.TaskInfoList.Count;
        }

        public static TaskInfo GetTaskInfoByIndex(this TaskComponent self, int index)
        {
            if (index < 0 || index >= self.TaskInfoList.Count)
            {
                return null;
            }

            return self.TaskInfoList[index].Entity;
        }

        public static TaskInfo GetTaskInfoById(this TaskComponent self, int Id)
        {
            self.TaskInfoDic.TryGetValue(Id, out EntityRef<TaskInfo> info);
            return info.Entity;
        }

        public static bool IsExistTaskComplete(this TaskComponent self)
        {
            foreach (EntityRef<TaskInfo> taskInfoRef in self.TaskInfoDic.Values)
            {
                TaskInfo taskInfo = taskInfoRef.Entity;
                if (taskInfo.IsTaskState(TaskState.Complete))
                {
                    return true;
                }
            }

            return false;
        }

        public static void AddOrUpdateTaskInfo(this TaskComponent self, TaskInfoProto proto)
        {
            TaskInfo taskInfo = self.GetTaskInfoById(proto.ConfigId);
            if (taskInfo == null)
            {
                taskInfo = self.AddChild<TaskInfo>();
                self.TaskInfoDic.Add(proto.ConfigId, taskInfo);
            }

            taskInfo.FromMessage(proto);
            EventSystem.Instance.Publish(self.Root(),new UpdateTaskInfo() { ClientScene = self.Root() });
        }
    }
}
