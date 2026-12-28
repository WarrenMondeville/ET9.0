using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_ItemUpdateOpInfoHandler:MessageHandler<Scene, M2C_ItemUpdateOpInfo>
    {
        protected override async UniTask Run(Scene scene, M2C_ItemUpdateOpInfo message)
        {
            if (message.Op == (int) ItemOp.Add)
            {
                //Item item = ItemFactory.Create(scene.Root(), message.ItemInfo);
                ItemHelper.AddItem(scene.Root(),message.ItemInfo,(ItemContainerType) message.ContainerType);
            }else if (message.Op == (int) ItemOp.Remove)
            {
                ItemHelper.RemoveItemById(scene.Root(),message.ItemInfo.ItemUid,(ItemContainerType) message.ContainerType);
            }
            await UniTask.CompletedTask;
        }
    }
}