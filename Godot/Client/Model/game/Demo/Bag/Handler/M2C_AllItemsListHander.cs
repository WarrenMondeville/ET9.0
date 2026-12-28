using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_AllItemsListHander: MessageHandler<Scene, M2C_AllItemList>
    {
        protected override async UniTask Run(Scene scene, M2C_AllItemList message)
        {
            ItemHelper.Clear(scene.Root(), (ItemContainerType) message.ContainerType);
            for (int i = 0; i < message.ItemInfoList.Count; i++)
            {
                //Item item = ItemFactory.Create(scene.Root(), message.ItemInfoList[i]);
                ItemHelper.AddItem(scene.Root(), message.ItemInfoList[i], (ItemContainerType) message.ContainerType);
            }

            await UniTask.CompletedTask;
        }
    }
}