using Cysharp.Threading.Tasks;
using System;

namespace Lemon
{
    public interface IMHandler
    {
        UniTask Handle(Entity entity, Address fromAddress, MessageObject actorMessage);
        Type GetRequestType();
        Type GetResponseType();
    }
}