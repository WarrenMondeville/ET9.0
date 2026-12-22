namespace ET.Server
{
    [EnableMethod]
    [ComponentOf(typeof(ConsoleComponent))]
    public partial class ModeContex: Entity, IAwake, IDestroy
    {
        public string Mode = "";

        private void Awake()
        {
            this.Mode = "";
        }

        private void Destroy()
        {
            this.Mode = "";
        }

        public class ModeContex_AwakeSystem: AwakeSystem<ModeContex>
        {
            protected override void Awake(ModeContex self)
            {
                self.Awake();
            }
        }

        public class ModeContex_DestroySystem: DestroySystem<ModeContex>
        {
            protected override void Destroy(ModeContex self)
            {
                self.Destroy();
            }
        }
    }
}
