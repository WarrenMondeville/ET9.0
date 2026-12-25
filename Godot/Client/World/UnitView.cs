using Godot;

namespace ET.Client
{
    public partial class GodotUnitComponent : Entity, IAwake<Node3D>, IDestroy
    {
        public Node3D Node { get; set; }

        public void Awake(Node3D node)
        {
            this.Node = node;
        }

        public void Destroy()
        {
            if (this.Node != null && GodotObject.IsInstanceValid(this.Node))
            {
                this.Node.QueueFree();
            }
            this.Node = null;
        }
    }

    [Event(SceneType.Current)]
    public class AfterUnitCreate_CreateUnitView : AEvent<Scene, AfterUnitCreate>
    {
        protected override async ETTask Run(Scene scene, AfterUnitCreate args)
        {
            Unit unit = args.Unit;
            Node3D node = null;
            ResourcesLoaderComponent loader = scene.GetComponent<ResourcesLoaderComponent>();
            const string unitScenePath = "res://Assets/Unit/Unit.tscn";
            if (loader != null && ResourceLoader.Exists(unitScenePath))
            {
                PackedScene prefab = await loader.LoadPackedSceneAsync(unitScenePath);
                if (prefab != null)
                {
                    node = prefab.Instantiate<Node3D>();
                }
            }

            if (node == null)
            {
                node = CreateFallbackUnit(unit);
            }

            GlobalComponent global = scene.Root().GetComponent<GlobalComponent>();
            global.UnitRoot.AddChild(node);
            node.Name = $"Unit_{unit.Id}";
            node.Position = GodotMath.ToGodot(unit.Position);
            node.Quaternion = GodotMath.ToGodot(unit.Rotation);
            unit.AddComponent<GodotUnitComponent, Node3D>(node);
        }

        private static Node3D CreateFallbackUnit(Unit unit)
        {
            Node3D root = new Node3D { Name = "FallbackUnit" };
            Color color = unit.ConfigId == 1001 ? new Color(0.25f, 0.55f, 0.95f) : new Color(0.85f, 0.3f, 0.25f);
            MeshInstance3D body = new MeshInstance3D
            {
                Name = "Body",
                Mesh = new CapsuleMesh { Radius = 0.45f, Height = 1.8f },
                MaterialOverride = new StandardMaterial3D { AlbedoColor = color },
                Position = new Vector3(0, 0.9f, 0),
            };
            root.AddChild(body);
            return root;
        }
    }

    [Event(SceneType.Current)]
    public class ChangePosition_SyncGodotNode : AEvent<Scene, ChangePosition>
    {
        protected override async ETTask Run(Scene scene, ChangePosition args)
        {
            GodotUnitComponent component = args.Unit.GetComponent<GodotUnitComponent>();
            if (component != null && component.Node != null && GodotObject.IsInstanceValid(component.Node))
            {
                component.Node.Position = GodotMath.ToGodot(args.Unit.Position);
            }
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.Current)]
    public class ChangeRotation_SyncGodotNode : AEvent<Scene, ChangeRotation>
    {
        protected override async ETTask Run(Scene scene, ChangeRotation args)
        {
            GodotUnitComponent component = args.Unit.GetComponent<GodotUnitComponent>();
            if (component != null && component.Node != null && GodotObject.IsInstanceValid(component.Node))
            {
                component.Node.Quaternion = GodotMath.ToGodot(args.Unit.Rotation);
            }
            await ETTask.CompletedTask;
        }
    }
}
