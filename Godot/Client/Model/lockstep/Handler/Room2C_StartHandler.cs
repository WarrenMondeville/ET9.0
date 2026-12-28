using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class Room2C_StartHandler: MessageHandler<Scene, Room2C_Start>
    {
        protected override async UniTask Run(Scene root, Room2C_Start message)
        {
            root.GetNode<ObjectWait>().Notify(new Wait_Room2C_Start() { Message = message });
            await UniTask.CompletedTask;
        }
    }
}
