using Xunit;

// 客户端测试依赖进程级静态 World / 单例 / 配表单例，用例并行会互相踩，所以整个测试程序集串行执行。
// 每个用例的初始化与 Scene 清理由 ClientTestBase 的构造函数与 IDisposable 负责。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
