using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_UpdateTaskInfoHandler:MessageHandler<Scene, M2C_UpdateTaskInfo>
    {
        protected override async UniTask Run(Scene scene, M2C_UpdateTaskInfo message)
        {
            scene.Root().GetNode<TaskNode>().AddOrUpdateTaskInfo(message.TaskInfoProto);
            await UniTask.CompletedTask;
        }
    }
}