using Xunit;

// Lemon 的 World / 单例 / ObjectPool / EventSystem 都是进程级静态状态（等价于服务端一个进程一份），
// 用例并行会互相踩，所以整个测试程序集串行执行。新增用例不需要再单独标注。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
