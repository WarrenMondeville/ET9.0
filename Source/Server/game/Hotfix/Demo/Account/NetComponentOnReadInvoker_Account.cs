using System;

namespace ET.Server
{
    [Invoke(SceneType.Account)]
    public class NetComponentOnReadInvoker_Account: AInvokeHandler<NetComponentOnRead>
    {
        public override void Handle(NetComponentOnRead args)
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
