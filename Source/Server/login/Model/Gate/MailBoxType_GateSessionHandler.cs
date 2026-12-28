namespace Lemon.Server
{
    [Invoke(MailBoxType.GateSession)]
    public class MailBoxType_GateSessionHandler: AInvokeHandler<MailBoxInvoker>
    {
        public override void Handle(MailBoxInvoker args)
        {
            MailBoxNode mailBoxNode = args.MailBoxNode;
            
            // 这里messageObject要发送出去，不能回收
            IMessage messageObject = args.MessageObject;
            
            if (mailBoxNode.Parent is PlayerSessionNode playerSessionNode)
            {
                playerSessionNode.Session?.Send(messageObject);
            }
        }
    }
}