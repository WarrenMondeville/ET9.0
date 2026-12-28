namespace Lemon
{
    public struct MailBoxInvoker
    {
        public Address FromAddress;
        public MessageObject MessageObject;
        public MailBoxNode MailBoxNode;
    }

    /// <summary>
    /// 挂上这个组件表示该Entity是一个Actor,接收的消息将会队列处理
    /// </summary>
    public partial class MailBoxNode: Entity, IAwake<int>, IDestroy
    {
        public long ParentInstanceId { get; set; }
        // Mailbox的类型
        public int MailBoxType { get; set; }

        public void Awake(int mailBoxType)
        {
            Fiber fiber = this.Fiber();
            this.MailBoxType = mailBoxType;
            this.ParentInstanceId = this.Parent.InstanceId;
            fiber.Mailboxes.Add(this);
        }

        public void Destroy()
        {
            this.Fiber().Mailboxes.Remove(this.ParentInstanceId);
        }

        // 加到mailbox
        public void Add(Address fromAddress, MessageObject messageObject)
        {
            // 根据mailboxType进行分发处理
            EventSystem.Instance.Invoke(this.MailBoxType, new MailBoxInvoker() {MailBoxNode = this, MessageObject = messageObject, FromAddress = fromAddress});
        }



    }
}
