using Cysharp.Threading.Tasks;
using System.Net;

namespace Lemon.Server
{
    public interface IHttpHandler
    {
        UniTask Handle(Scene scene, HttpListenerContext context);
    }
}