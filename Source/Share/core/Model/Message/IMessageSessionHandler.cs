using System;

namespace Lemon
{
    public interface IMessageSessionHandler
    {
        void Handle(Session session, object message);
        Type GetMessageType();

        Type GetResponseType();
    }
}