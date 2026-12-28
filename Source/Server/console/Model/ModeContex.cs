namespace Lemon.Server
{
    public partial class ModeContex: Entity, IAwake, IDestroy
    {
        public string Mode = "";

        public void Awake()
        {
            this.Mode = "";
        }

        public void Destroy()
        {
            this.Mode = "";
        }


    }
}
