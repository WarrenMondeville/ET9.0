namespace ET.Client
{
    public partial class ClientSessionErrorComponent: Entity, IAwake, IDestroy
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
            fiber.Root.GetComponent<ProcessInnerSender>().Send(new ActorId(fiber.Process, SceneType.Main), message);
        }



    }
}