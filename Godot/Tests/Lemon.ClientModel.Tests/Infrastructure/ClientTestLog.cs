using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Lemon.ClientTests
{
    /// <summary>
    /// 客户端测试宿主用的日志实现：不写文件、不打 Unity Console，按级别收集。
    ///
    /// 客户端大量业务逻辑用 <c>Log.Error</c> / <c>Log.Warning</c> 兜底而不抛异常
    /// （红点节点重复、UI 绑定节点缺失、配表索引越界等），所以"这段逻辑没有产生 Error"
    /// 本身就是一条可断言的不变量。
    ///
    /// 为什么需要自己的 LogInvoker：<c>Assets/Scripts/Loader</c> 里的 <c>LogInvoker_Unity</c>
    /// 与本文件的 <c>ClientTestLogInvoker</c> 处理同一个 <c>(LogInvoker, ILog)</c> key，
    /// 同时进 CodeTypes 会让 EventSystem 抛 "action type duplicate"。测试宿主的 CodeTypes
    /// 故意不包含 Lemon.Loader，改由这里提供 ILog（见 ClientTestHost.Initialize）。
    /// </summary>
    public class ClientTestLog: ILog
    {
        public static readonly ClientTestLog Instance = new();

        private readonly object syncObj = new();

        private readonly List<string> errors = new();

        private readonly List<string> warnings = new();

        private ClientTestLog()
        {
        }

        /// <summary>收集到的 Error（线程安全快照）。</summary>
        public string[] GetErrors()
        {
            lock (this.syncObj)
            {
                return this.errors.ToArray();
            }
        }

        /// <summary>收集到的 Warning（线程安全快照）。</summary>
        public string[] GetWarnings()
        {
            lock (this.syncObj)
            {
                return this.warnings.ToArray();
            }
        }

        public void Clear()
        {
            lock (this.syncObj)
            {
                this.errors.Clear();
                this.warnings.Clear();
            }
        }

        public void Trace(string message)
        {
        }

        public void Info(string message)
        {
        }

        public void Debug(string message)
        {
        }

        public void Warning(string message)
        {
            lock (this.syncObj)
            {
                // Log.Warning 打的字符串带调用栈，取第一行足够定位
                this.warnings.Add(message);
            }
        }

        public void Error(string message)
        {
            lock (this.syncObj)
            {
                this.errors.Add(message);
            }
        }

        public void Error(Exception e)
        {
            lock (this.syncObj)
            {
                this.errors.Add(e.ToString());
            }
        }

        public void Trace(ref DefaultInterpolatedStringHandler message) { }
        public void Warning(ref DefaultInterpolatedStringHandler message) { this.Warning(message.ToStringAndClear()); }
        public void Info(ref DefaultInterpolatedStringHandler message) { }
        public void Debug(ref DefaultInterpolatedStringHandler message) { }
        public void Error(ref DefaultInterpolatedStringHandler message) { this.Error(message.ToStringAndClear()); }
    }

    /// <summary>
    /// 替掉客户端 Lemon.Loader 的 <c>LogInvoker_Unity</c>：测试期间日志进 <see cref="ClientTestLog"/>。
    /// </summary>
    [Invoke]
    public class ClientTestLogInvoker: AInvokeHandler<LogInvoker, ILog>
    {
        public override ILog Handle(LogInvoker args)
        {
            return ClientTestLog.Instance;
        }
    }
}
