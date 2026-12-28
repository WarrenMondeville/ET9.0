using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.NetClient)]
    public class A2NetClient_MessageHandler: MessageHandler<Scene, A2NetClient_Message>
    {
        protected override async UniTask Run(Scene root, A2NetClient_Message message)
        {
            root.GetNode<SessionNode>().Session.Send(message.MessageObject);
            await UniTask.CompletedTask;
        }
    }
}