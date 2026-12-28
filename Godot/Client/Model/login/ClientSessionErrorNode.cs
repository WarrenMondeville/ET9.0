namespace Lemon.Client
{
    public partial class ClientSessionErrorNode: Entity, IAwake, IDestroy
    {

        public void Awake()
        {

        }

        public void Destroy()
        {
            Fiber fiber = this.Fiber();
            if (fiber.IsDisposed)
            {
                return;
            }
            NetClient2Main_SessionDispose message = NetClient2Main_SessionDispose.Create();
            message.Error = this.GetParent<Session>().Error;
            fiber.Root.GetNode<ProcessInnerSender>().Send(new ActorId(fiber.Process, SceneType.Main), message);
        }



    }
}