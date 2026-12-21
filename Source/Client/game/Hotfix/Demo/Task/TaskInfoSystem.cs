namespace ET.Client
{
    [FriendOf(typeof(ET.TaskInfo))]
    public class TaskInfoAwakeSystem: AwakeSystem<TaskInfo, int>
    {
        protected override void Awake(TaskInfo self, int a)
        {
            self.ConfigId = a;
            self.TaskProgress = 0;
            self.TaskState = (int) TaskState.Doing;
        }
    }

    [FriendOf(typeof(ET.TaskInfo))]
    public class TaskInfoDestroySystem: DestroySystem<TaskInfo>
    {
        protected override void Destroy(TaskInfo self)
        {
            self.ConfigId = 0;
            self.TaskProgress = 0;
            self.TaskState = (int) TaskState.None;
        }
    }

    [FriendOf(typeof (ET.TaskInfo))]
    public static class TaskInfoSystem
    {

        public static void FromMessage(this TaskInfo self, TaskInfoProto proto)
        {
            self.ConfigId = proto.ConfigId;
            self.TaskProgress = proto.TaskProgress;
            self.TaskState = proto.TaskState;
        }

        public static TaskInfoProto ToMessage(this TaskInfo self)
        {
            TaskInfoProto proto = TaskInfoProto.Create();

            proto.ConfigId = self.ConfigId;
            proto.TaskProgress = self.TaskProgress;
            proto.TaskState = self.TaskState;
            return proto;
        }

        public static void SetTaskState(this TaskInfo self, TaskState taskState)
        {
            self.TaskState = (int) taskState;
        }

        public static bool IsTaskState(this TaskInfo self, TaskState taskState)
        {
            return self.TaskState == (int) taskState;
        }

        public static bool IsCompleteProgress(this TaskInfo self)
        {
            return self.TaskProgress >= TaskConfigCategory.Instance.Get(self.ConfigId).TaskTargetCount;
        }

        public static void UpdateProgress(this TaskInfo self, int count)
        {
            var taskActionType = TaskConfigCategory.Instance.Get(self.ConfigId).Type;
            var config = TaskActionConfigCategory.Instance.Get(taskActionType);
            switch ((TaskProgressType) config.Type)
            {
                case TaskProgressType.Add:
                    self.TaskProgress += count;
                    break;
                case TaskProgressType.Sub:
                    self.TaskProgress -= count;
                    break;
                case TaskProgressType.Update:
                    self.TaskProgress = count;
                    break;
            }
        }

        public static void TryCompleteTask(this TaskInfo self)
        {
            if (self.IsCompleteProgress() && self.IsTaskState(TaskState.Doing))
            {
                self.SetTaskState(TaskState.Complete);
            }
        }
    }
}