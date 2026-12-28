using System;
using System.Collections.Generic;

namespace Lemon.Tests.Infrastructure
{
    /// <summary>
    /// 测试用日志实现：不写文件、不打屏，按级别收集。
    /// 用例可以断言「这段逻辑没有产生 Error 日志」（服务端大量逻辑用 Log.Error 兜底而不抛异常）。
    /// </summary>
    public class LemonTestLog: ILog
    {
        public static readonly LemonTestLog Instance = new();

        private readonly object syncObj = new();

        private readonly List<string> errors = new();

        private LemonTestLog()
        {
        }

        /// <summary>测试期间收集到的错误日志（线程安全快照）</summary>
        public string[] GetErrors()
        {
            lock (this.syncObj)
            {
                return this.errors.ToArray();
            }
        }

        public void Clear()
        {
            lock (this.syncObj)
            {
                this.errors.Clear();
            }
        }

        public void Trace(string message)
        {
        }

        public void Warning(string message)
        {
        }

        public void Info(string message)
        {
        }

        public void Debug(string message)
        {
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

        public void Trace(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message)
        {
        }

        public void Warning(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message)
        {
        }

        public void Info(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message)
        {
        }

        public void Debug(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message)
        {
        }

        public void Error(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message)
        {
            this.Error(message.ToStringAndClear());
        }
    }

    /// <summary>
    /// 覆盖服务端的 <c>LogInvoker_NLog</c>（它会把日志写进 ./Logs 并要求 NLog.config）。
    /// 测试宿主的 CodeTypes 故意不包含 Lemon.Loader 程序集，改由这里提供 ILog。
    /// </summary>
    [Invoke]
    public class LemonTestLogInvoker: AInvokeHandler<LogInvoker, ILog>
    {
        public override ILog Handle(LogInvoker args)
        {
            return LemonTestLog.Instance;
        }
    }
}
