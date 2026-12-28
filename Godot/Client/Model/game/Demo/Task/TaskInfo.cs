namespace Lemon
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
    public partial class TaskInfo: Entity, IAwake, IAwake<int>, IDestroy
#if SERVER
     ,ISerializeToEntity
#endif
    
    {
            public void Awake()
            {
            }

        public int ConfigId = 0;

        public int TaskState = 0;

        public int TaskProgress = 0;

        public void Awake(int a)
        {
            this.ConfigId = a;
            this.TaskProgress = 0;
            this.TaskState = (int) Lemon.TaskState.Doing;
        }

        public void Destroy()
        {
            this.ConfigId = 0;
            this.TaskProgress = 0;
            this.TaskState = (int) Lemon.TaskState.None;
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
            if (this.IsCompleteProgress() && this.IsTaskState(Lemon.TaskState.Doing))
            {
                this.SetTaskState(Lemon.TaskState.Complete);
            }
        }



    }
}