using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [MessageHandler(SceneType.LSMatch)]
    public class G2Match_MatchHandler: MessageHandler<Scene, G2Match_Match, Match2G_Match>
    {
        protected override async UniTask Run(Scene scene, G2Match_Match request, Match2G_Match response)
        {
            MatchNode matchNode = scene.GetNode<MatchNode>();
            matchNode.Match(request.Id).Forget();
            await UniTask.CompletedTask;
        }
    }
}
