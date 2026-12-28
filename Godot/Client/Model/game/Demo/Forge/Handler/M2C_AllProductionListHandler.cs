using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_AllProductionListHandler: MessageHandler<Scene, M2C_AllproductionList>
    {
        protected override async UniTask Run(Scene scene, M2C_AllproductionList message)
        {
            foreach (var productionProto in message.ProductionProtoList)
            {
                scene.Root().GetNode<ForgeNode>().AddOrUpdateProductionQueue(productionProto);
            }
            await UniTask.CompletedTask;
        }
    }
}