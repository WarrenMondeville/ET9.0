namespace ET.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_AllProductionListHandler: MessageHandler<Scene, M2C_AllproductionList>
    {
        protected override async ETTask Run(Scene scene, M2C_AllproductionList message)
        {
            foreach (var productionProto in message.ProductionProtoList)
            {
                scene.Root().GetComponent<ForgeComponent>().AddOrUpdateProductionQueue(productionProto);
            }
            await ETTask.CompletedTask;
        }
    }
}