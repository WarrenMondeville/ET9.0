using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    [MessageSessionHandler(SceneType.Gate)]
    public class C2G_MatchHandler: MessageSessionHandler<C2G_Match, G2C_Match>
    {
        protected override async UniTask Run(Session session, C2G_Match request, G2C_Match response)
        {
            Player player = session.GetNode<SessionPlayerNode>().Player;

            StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetOneBySceneType(session.Zone(), SceneType.LSMatch);

            G2Match_Match g2MatchMatch = G2Match_Match.Create();
            g2MatchMatch.Id = player.Id;
            await session.Root().GetNode<MessageSender>().Call(startSceneConfig.ActorId, g2MatchMatch);
        }
    }
}
