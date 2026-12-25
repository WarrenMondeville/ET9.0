namespace ET.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_AllTaskInfoListHandler:MessageHandler<Scene, M2C_AllTaskInfoList>
    {
        protected override async ETTask Run(Scene scene, M2C_AllTaskInfoList message)
        {
            foreach (TaskInfoProto proto in message.TaskInfoProtoLis)
            {
                scene.Root().GetComponent<TaskComponent>().AddOrUpdateTaskInfo(proto);
            }

            await ETTask.CompletedTask;
        }
    }
}