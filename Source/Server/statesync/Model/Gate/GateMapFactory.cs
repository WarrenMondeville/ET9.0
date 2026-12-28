using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    public static class GateMapFactory
    {
        public static async UniTask<Scene> Create(Entity parent, long id, long instanceId, string name)
        {
            await UniTask.CompletedTask;
            Scene scene = EntitySceneFactory.CreateScene(parent, id, instanceId, SceneType.Map, name);
            scene.AddNode<UnitNode>();
            scene.AddNode<AOIManagerNode>();
            scene.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            
            return scene;
        }
        
    }
}