using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_EquipItemHandler : MessageHandler<Scene, M2C_EquipItem>
    {
        protected override UniTask Run(Scene scene, M2C_EquipItem message)
        {
            throw new System.NotImplementedException();
        }
    }

}