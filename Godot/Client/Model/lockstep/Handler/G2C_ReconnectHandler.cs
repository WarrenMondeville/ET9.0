using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class G2C_ReconnectHandler: MessageHandler<Scene, G2C_Reconnect>
    {
        protected override async UniTask Run(Scene root, G2C_Reconnect message)
        {
            await LSSceneChangeHelper.SceneChangeToReconnect(root, message);
            await UniTask.CompletedTask;
        }
    }
}
