namespace ET.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class M2C_EquipItemHandler : MessageHandler<Scene, M2C_EquipItem>
    {
        protected override ETTask Run(Scene scene, M2C_EquipItem message)
        {
            throw new System.NotImplementedException();
        }
    }

}