using System;
using System.Runtime.CompilerServices;
using Godot;

namespace Lemon
{
    [Invoke]
    public class LogInvoker_Godot : AInvokeHandler<LogInvoker, ILog>
    {
        public override ILog Handle(LogInvoker args)
        {
            return new GodotLogger(args.SceneName, args.Fiber);
        }
    }

    public class GodotLogger : ILog
    {
        private readonly string prefix;

        public GodotLogger(string sceneName = "Client", int fiber = 0)
        {
            this.prefix = fiber == 0 ? $"[{sceneName}]" : $"[{sceneName}:{fiber}]";
        }

        public void Trace(string message)
        {
            GD.Print($"{this.prefix} {message}");
        }

        public void Warning(string message)
        {
            GD.Print($"{this.prefix} [WARN] {message}");
        }

        public void Info(string message)
        {
            GD.Print($"{this.prefix} {message}");
        }

        public void Debug(string message)
        {
            GD.Print($"{this.prefix} [DEBUG] {message}");
        }

        public void Error(string message)
        {
            GD.PrintErr($"{this.prefix} [ERROR] {message}");
        }

        public void Error(Exception e)
        {
            GD.PrintErr($"{this.prefix} [ERROR] {e}");
        }

        public void Trace(ref DefaultInterpolatedStringHandler message)
        {
            GD.Print($"{this.prefix} {message.ToStringAndClear()}");
        }

        public void Warning(ref DefaultInterpolatedStringHandler message)
        {
            GD.Print($"{this.prefix} [WARN] {message.ToStringAndClear()}");
        }

        public void Info(ref DefaultInterpolatedStringHandler message)
        {
            GD.Print($"{this.prefix} {message.ToStringAndClear()}");
        }

        public void Debug(ref DefaultInterpolatedStringHandler message)
        {
            GD.Print($"{this.prefix} [DEBUG] {message.ToStringAndClear()}");
        }

        public void Error(ref DefaultInterpolatedStringHandler message)
        {
            GD.PrintErr($"{this.prefix} [ERROR] {message.ToStringAndClear()}");
        }
    }
}
