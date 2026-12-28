using System;

namespace Lemon.Server
{
    [Invoke(SceneType.Account)]
    public class NetNodeOnReadInvoker_Account: AInvokeHandler<NetNodeOnRead>
    {
        public override void Handle(NetNodeOnRead args)
        {
            object message = args.Message;
            switch (message)
            {
                case ISessionMessage:
                {
                    MessageSessionDispatcher.Instance.Handle(args.Session, message);
                    break;
                }
                default:
                {
                    throw new Exception($"not found handler: {message}");
                }
            }
        }
    }
}
