using ET.GodotClient;
using Godot;

namespace ET.Client
{
    public partial class GlobalComponent: Entity, IAwake
    {
        public static GlobalComponent Instance;

        public Node Global { get; set; }
        public Node3D SceneRoot { get; set; }
        public Node3D UnitRoot { get; set; }
        public CanvasLayer UILayer { get; set; }
        public Control UIRoot { get; set; }
        public Control NormalRoot { get; set; }
        public Control PopUpRoot { get; set; }
        public Control FixedRoot { get; set; }
        public Control OtherRoot { get; set; }
        public Node3D CurrentSceneNode { get; set; }

        public void Awake()
        {
            GlobalComponent.Instance = this;
            GodotBootstrap bootstrap = GodotBootstrap.Instance;
            this.Global = bootstrap.GlobalRoot;
            this.SceneRoot = bootstrap.SceneRoot;
            this.UnitRoot = bootstrap.UnitRoot;
            this.UILayer = bootstrap.UILayer;
            this.UIRoot = bootstrap.NormalRoot;
            this.NormalRoot = bootstrap.NormalRoot;
            this.PopUpRoot = bootstrap.PopUpRoot;
            this.FixedRoot = bootstrap.FixedRoot;
            this.OtherRoot = bootstrap.OtherRoot;
        }
    }
}
