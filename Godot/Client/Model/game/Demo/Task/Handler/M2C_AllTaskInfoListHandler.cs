using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_AllTaskInfoListHandler:MessageHandler<Scene, M2C_AllTaskInfoList>
    {
        protected override async UniTask Run(Scene scene, M2C_AllTaskInfoList message)
        {
            foreach (TaskInfoProto proto in message.TaskInfoProtoLis)
            {
                scene.Root().GetNode<TaskNode>().AddOrUpdateTaskInfo(proto);
            }

            await UniTask.CompletedTask;
        }
    }
}