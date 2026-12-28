using System;
using Xunit;

namespace Lemon.ClientTests
{
    /// <summary>
    /// 客户端用例基类：每个用例一套干净的 Scene，结束后销毁，避免用例之间互相影响。
    /// xUnit 每个 [Fact] 都会新建一次测试类实例：构造函数做初始化，<see cref="Dispose"/> 做清理。
    ///
    /// 约定：
    ///   * <see cref="Root"/> 是"客户端根场景"（SceneType.StateSync），挂 EntryEvent3_InitClient 的业务组件；
    ///   * 需要 Unit 的用例自己调 <see cref="ClientTestHost.CreateMyUnit"/>；
    ///   * 需要红点的用例自己调 <see cref="ClientTestHost.AddRedDot"/>；
    ///   * 断言"没有 Error 日志"用 <see cref="ClientTestHost.Log"/>。
    /// </summary>
    public abstract class ClientTestBase: IDisposable
    {
        private Scene root;

        protected ClientTestBase()
        {
            ClientTestHost.EnsureInitialized();
            ClientTestHost.ClearLog();
        }

        /// <summary>
        /// 本用例的客户端根场景。懒创建：只测纯函数/配表/协议的用例不该付一次建场景的代价
        /// （ENABLE_VIEW 下每个 Entity 都会生成 GameObject）。
        /// </summary>
        protected Scene Root => this.root ??= ClientTestHost.CreateClientScene(this.GetType().Name);

        public void Dispose()
        {
            this.root = null;
            ClientTestHost.DisposeScenes();
            GC.SuppressFinalize(this);
        }

        /// <summary>断言本用例没有产生 Error 日志（客户端逻辑普遍用 Log.Error 兜底而不抛异常）。</summary>
        protected static void AssertNoErrorLog(string context)
        {
            string[] errors = ClientTestHost.Log.GetErrors();
            Assert.True(errors.Length == 0, $"{context} 期间产生了 Error 日志：\n" + string.Join("\n", errors));
        }

        /// <summary>断言收集到了包含指定片段的 Error 日志。</summary>
        protected static void AssertErrorLogContains(string expectedFragment, string context)
        {
            string[] errors = ClientTestHost.Log.GetErrors();
            foreach (string error in errors)
            {
                if (error.Contains(expectedFragment))
                {
                    return;
                }
            }

            Assert.Fail($"{context}：期望 Error 日志包含「{expectedFragment}」，实际收集到 {errors.Length} 条：\n"
                    + string.Join("\n", errors));
        }
    }
}
