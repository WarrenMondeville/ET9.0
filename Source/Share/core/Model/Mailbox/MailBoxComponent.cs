namespace ET
{
    public struct MailBoxInvoker
    {
        public Address FromAddress;
        public MessageObject MessageObject;
        public MailBoxComponent MailBoxComponent;
    }

    /// <summary>
    /// 挂上这个组件表示该Entity是一个Actor,接收的消息将会队列处理
    /// </summary>
    [EnableMethod]
    [ComponentOf]
    public partial class MailBoxComponent: Entity, IAwake<int>, IDestroy
    {
        public long ParentInstanceId { get; set; }
        // Mailbox的类型
        public int MailBoxType { get; set; }

        private void Awake(int mailBoxType)
        {
            Fiber fiber = this.Fiber();
            this.MailBoxType = mailBoxType;
            this.ParentInstanceId = this.Parent.InstanceId;
            fiber.Mailboxes.Add(this);
        }

        private void Destroy()
        {
            this.Fiber().Mailboxes.Remove(this.ParentInstanceId);
        }

        // 加到mailbox
        public void Add(Address fromAddress, MessageObject messageObject)
        {
            // 根据mailboxType进行分发处理
            EventSystem.Instance.Invoke(this.MailBoxType, new MailBoxInvoker() {MailBoxComponent = this, MessageObject = messageObject, FromAddress = fromAddress});
        }

        public class MailBoxComponent_int_AwakeSystem: AwakeSystem<MailBoxComponent, int>
        {
            protected override void Awake(MailBoxComponent self, int mailBoxType)
            {
                self.Awake(mailBoxType);
            }
        }

        public class MailBoxComponent_DestroySystem: DestroySystem<MailBoxComponent>
        {
            protected override void Destroy(MailBoxComponent self)
            {
                self.Destroy();
            }
        }

    }
}
