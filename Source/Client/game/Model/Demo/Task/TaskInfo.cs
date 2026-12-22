namespace ET
{
    public enum TaskState
    {
        None,
        Doing,
        Complete,
        Recieved,
    }

    public enum TaskActionType
    {
        None,
        UpLevel,//升级
        MakeItem,//打造
        Adventure,//冒险通关
    }

    public enum TaskProgressType
    {
        None,
        Add,
        Sub,
        Update,
    }
    [EnableMethod]
    [ChildOf(typeof(TaskComponent))]
    public partial class TaskInfo: Entity, IAwake, IAwake<int>, IDestroy
#if SERVER
     ,ISerializeToEntity
#endif
    
    {
        public int ConfigId = 0;

        public int TaskState = 0;

        public int TaskProgress = 0;

        private void Awake(int a)
        {
            this.ConfigId = a;
            this.TaskProgress = 0;
            this.TaskState = (int) ET.TaskState.Doing;
        }

        private void Destroy()
        {
            this.ConfigId = 0;
            this.TaskProgress = 0;
            this.TaskState = (int) ET.TaskState.None;
        }

        public void FromMessage(TaskInfoProto proto)
        {
            this.ConfigId = proto.ConfigId;
            this.TaskProgress = proto.TaskProgress;
            this.TaskState = proto.TaskState;
        }

        public TaskInfoProto ToMessage()
        {
            TaskInfoProto proto = TaskInfoProto.Create();

            proto.ConfigId = this.ConfigId;
            proto.TaskProgress = this.TaskProgress;
            proto.TaskState = this.TaskState;
            return proto;
        }

        public void SetTaskState(TaskState taskState)
        {
            this.TaskState = (int) taskState;
        }

        public bool IsTaskState(TaskState taskState)
        {
            return this.TaskState == (int) taskState;
        }

        public bool IsCompleteProgress()
        {
            return this.TaskProgress >= TaskConfigCategory.Instance.Get(this.ConfigId).TaskTargetCount;
        }

        public void UpdateProgress(int count)
        {
            var taskActionType = TaskConfigCategory.Instance.Get(this.ConfigId).Type;
            var config = TaskActionConfigCategory.Instance.Get(taskActionType);
            switch ((TaskProgressType) config.Type)
            {
                case TaskProgressType.Add:
                    this.TaskProgress += count;
                    break;
                case TaskProgressType.Sub:
                    this.TaskProgress -= count;
                    break;
                case TaskProgressType.Update:
                    this.TaskProgress = count;
                    break;
            }
        }

        public void TryCompleteTask()
        {
            if (this.IsCompleteProgress() && this.IsTaskState(ET.TaskState.Doing))
            {
                this.SetTaskState(ET.TaskState.Complete);
            }
        }

        public class TaskInfo_int_AwakeSystem: AwakeSystem<TaskInfo, int>
        {
            protected override void Awake(TaskInfo self, int a)
            {
                self.Awake(a);
            }
        }

        public class TaskInfo_DestroySystem: DestroySystem<TaskInfo>
        {
            protected override void Destroy(TaskInfo self)
            {
                self.Destroy();
            }
        }

    }
}