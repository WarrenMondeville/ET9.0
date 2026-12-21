namespace ET.Client
{
    [MessageHandler(SceneType.StateSync)]
    public class NoticeUnitNumericHandler:MessageHandler<Scene, M2C_NoticeUnitNumeric>
    {
        protected override async ETTask Run(Scene scene, M2C_NoticeUnitNumeric message)
        {
            scene.Root()?.CurrentScene()?.GetComponent<UnitComponent>()?.Get(message.UnitId)?
                    .GetComponent<NumericComponent>()?.Set(message.NumericType,message.NewValue);
            await ETTask.CompletedTask;
        }
    }
}