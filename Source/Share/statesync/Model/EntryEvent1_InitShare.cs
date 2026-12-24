using Unity.Mathematics;

namespace ET
{
    [Event(SceneType.StateSync)]
    public class EntryEvent1_InitShare: AEvent<Scene, EntryEvent1>
    {
        // Bson 结构体注册是进程级的；多个 Scene 都会发布 EntryEvent1（测试/多纤程宿主），
        // MongoDB 对同一类型重复 RegisterSerializer 会抛异常，所以只注册一次。
        private static bool bsonStructsRegistered;

        protected override async ETTask Run(Scene root, EntryEvent1 args)
        {
            root.AddComponent<TimerComponent>();
            root.AddComponent<CoroutineLockComponent>();
            root.AddComponent<ObjectWait>();
            root.AddComponent<MailBoxComponent, int>(MailBoxType.UnOrderedMessage);
            root.AddComponent<ProcessInnerSender>();

            if (!bsonStructsRegistered)
            {
                MongoRegister.RegisterStruct<float2>();
                MongoRegister.RegisterStruct<float3>();
                MongoRegister.RegisterStruct<float4>();
                MongoRegister.RegisterStruct<quaternion>();
                bsonStructsRegistered = true;
            }

            await ETTask.CompletedTask;
        }
    }
}