using Cysharp.Threading.Tasks;
using TrueSync;

namespace Lemon
{
    /// <summary>
    /// 帧同步模块的启动注册。
    ///
    /// TrueSync 的 FP/TSVector/TSQuaternion 是自定义结构体，Bson（Entity.ToBson / ToJson 日志）需要
    /// StructBsonSerialize 才能正确读写；这些类型编译在 Lemon.Model 里，不能放在 Lemon.Core 的
    /// MongoRegister.Init 中，只能在这里注册。
    ///
    /// 注册是进程级的，而每个 Scene 都会发布 EntryEvent1（测试里会创建很多 Scene），
    /// MongoDB 对同一类型重复 RegisterSerializer 会抛异常，所以这里加一次性标记。
    /// </summary>
    [Event(SceneType.StateSync)]
    public class LSEntryEvent1_InitShare: AEvent<Scene, EntryEvent1>
    {
        private static bool registered;

        protected override async UniTask Run(Scene root, EntryEvent1 args)
        {
            if (!registered)
            {
                RegisterBsonStructs();
                registered = true;
            }

            await UniTask.CompletedTask;
        }

        private static void RegisterBsonStructs()
        {
            MongoRegister.RegisterStruct<FP>();
            MongoRegister.RegisterStruct<TSVector>();
            MongoRegister.RegisterStruct<TSVector2>();
            MongoRegister.RegisterStruct<TSVector4>();
            MongoRegister.RegisterStruct<TSQuaternion>();
        }
    }
}
