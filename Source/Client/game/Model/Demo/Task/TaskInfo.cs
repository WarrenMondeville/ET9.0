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
    [ChildOf(typeof(TaskComponent))]
    public class TaskInfo: Entity, IAwake, IAwake<int>, IDestroy
#if SERVER
     ,ISerializeToEntity
#endif
    
    {
        public int ConfigId = 0;

        public int TaskState = 0;

        public int TaskProgress = 0;
    }
}