using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon
{
    [Event(SceneType.StateSync)]
    public class EntryEvent1_InitShare: AEvent<Scene, EntryEvent1>
    {
        // Bson 结构体注册是进程级的；多个 Scene 都会发布 EntryEvent1（测试/多纤程宿主），
        // MongoDB 对同一类型重复 RegisterSerializer 会抛异常，所以只注册一次。
        private static bool bsonStructsRegistered;

        protected override async UniTask Run(Scene root, EntryEvent1 args)
        {
            root.AddNode<TimerNode>();
            root.AddNode<CoroutineLockNode>();
            root.AddNode<ObjectWait>();
            root.AddNode<MailBoxNode, int>(MailBoxType.UnOrderedMessage);
            root.AddNode<ProcessInnerSender>();

            if (!bsonStructsRegistered)
            {
                MongoRegister.RegisterStruct<float2>();
                MongoRegister.RegisterStruct<float3>();
                MongoRegister.RegisterStruct<float4>();
                MongoRegister.RegisterStruct<quaternion>();
                bsonStructsRegistered = true;
            }

            await UniTask.CompletedTask;
        }
    }
}