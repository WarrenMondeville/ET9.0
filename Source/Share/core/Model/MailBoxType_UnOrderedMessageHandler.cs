using Cysharp.Threading.Tasks;
namespace Lemon
{
    [Invoke(MailBoxType.UnOrderedMessage)]
    public class MailBoxType_UnOrderedMessageHandler: AInvokeHandler<MailBoxInvoker>
    {
        public override void Handle(MailBoxInvoker args)
        {
            HandleAsync(args).Forget();
        }
        
        private static async UniTask HandleAsync(MailBoxInvoker args)
        {
            MailBoxNode mailBoxNode = args.MailBoxNode;
            
            MessageObject messageObject = args.MessageObject;
            
            await MessageDispatcher.Instance.Handle(mailBoxNode.Parent, args.FromAddress, messageObject);
        }
    }
}