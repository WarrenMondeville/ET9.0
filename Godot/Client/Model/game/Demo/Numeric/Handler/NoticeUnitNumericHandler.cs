using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class NoticeUnitNumericHandler:MessageHandler<Scene, M2C_NoticeUnitNumeric>
    {
        protected override async UniTask Run(Scene scene, M2C_NoticeUnitNumeric message)
        {
            CurrentScenesNode.CurrentScene(scene.Root())?.GetNode<UnitNode>()?.Get(message.UnitId)?
                    .GetNode<NumericNode>()?.Set(message.NumericType,message.NewValue);
            await UniTask.CompletedTask;
        }
    }
}