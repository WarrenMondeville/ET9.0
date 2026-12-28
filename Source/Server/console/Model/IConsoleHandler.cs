using Cysharp.Threading.Tasks;
namespace Lemon.Server
{
    public interface IConsoleHandler
    {
        UniTask Run(Fiber fiber, ModeContex contex, string content);
    }
}