using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 整个测试程序集的前后处理：拉起一次客户端 World，结束时把 ENABLE_VIEW 建的 Global 层级收掉。
    ///
    /// 注意：World 是进程级静态状态，所以这里只做一次；每个 Fixture 内部靠 <see cref="ClientTestBase"/>
    /// 建/毁自己的 Scene。
    ///
    /// 关于并行：Unity Test Framework 默认顺序执行；ET 的 World / 单例是进程级静态状态，
    /// 新增 Fixture 时不要标 [Parallelizable]。
    ///
    /// 关于日志：依赖 Unity Test Framework 的默认策略（用例期间出现未预期的 Error/Exception 即失败）。
    /// 客户端 ENABLE_VIEW 在 EditMode 下销毁 Entity 的 GameObject 时，曾经会打
    /// "Destroy may not be called from edit mode!" 的 Error（每销毁一个 Entity 一条）；
    /// 根因已在 ET.Core 修掉（`Entity.IsRegister = false` 在非 PlayMode 下改走 DestroyImmediate），
    /// 所以这里<b>不再</b>关闭 ignoreFailingMessages —— 保留这个失败信号，回归时能立刻发现。
    /// </summary>
    [SetUpFixture]
    public class ClientTestSession
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ClientTestHost.EnsureInitialized();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ClientTestHost.Shutdown();
        }
    }
}
