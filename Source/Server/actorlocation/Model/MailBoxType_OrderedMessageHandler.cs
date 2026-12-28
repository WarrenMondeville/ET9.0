using Cysharp.Threading.Tasks;
namespace Lemon
{
    [Invoke(MailBoxType.OrderedMessage)]
    public class MailBoxType_OrderedMessageHandler: AInvokeHandler<MailBoxInvoker>
    {
        public override void Handle(MailBoxInvoker args)
        {
            HandleInner(args).Forget();
        }

        private static async UniTask HandleInner(MailBoxInvoker args)
        {
            MailBoxNode mailBoxNode = args.MailBoxNode;
            
            MessageObject messageObject = args.MessageObject;

            Fiber fiber = mailBoxNode.Fiber();
            if (fiber.IsDisposed)
            {
                return;
            }

            long instanceId = mailBoxNode.InstanceId;
            using (await fiber.Root.GetNode<CoroutineLockNode>().Wait(CoroutineLockType.Mailbox, mailBoxNode.ParentInstanceId))
            {
                if (mailBoxNode.InstanceId != instanceId)
                {
                    if (messageObject is IRequest request)
                    {
                        IResponse resp = MessageHelper.CreateResponse(request.GetType(), request.RpcId, ErrorCode.ERR_NotFoundActor);
                        mailBoxNode.Root().GetNode<ProcessInnerSender>().Reply(args.FromAddress, resp);
                    }
                    return;
                }
                await MessageDispatcher.Instance.Handle(mailBoxNode.Parent, args.FromAddress, messageObject);
            }
        }
    }
}