namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Session))]
    public partial class ClientSessionErrorComponent: Entity, IAwake, IDestroy
    {

        private void Awake()
        {

        }

        private void Destroy()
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

        public class ClientSessionErrorComponent_AwakeSystem: AwakeSystem<ClientSessionErrorComponent>
        {
            protected override void Awake(ClientSessionErrorComponent self)
            {
                self.Awake();
            }
        }

        public class ClientSessionErrorComponent_DestroySystem: DestroySystem<ClientSessionErrorComponent>
        {
            protected override void Destroy(ClientSessionErrorComponent self)
            {
                self.Destroy();
            }
        }

    }
}