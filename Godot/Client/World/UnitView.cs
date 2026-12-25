using System;
using System.Collections.Generic;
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

    public static class GodotUnitAnimation
    {
        private static readonly Dictionary<string, string> AnimationFiles = new Dictionary<string, string>
        {
            { "Attack", "res://Assets/Unit/Skeleton/Ani/Skeleton@Attack.FBX" },
            { "Damage", "res://Assets/Unit/Skeleton/Ani/Skeleton@Damage.FBX" },
            { "Death", "res://Assets/Unit/Skeleton/Ani/Skeleton@Death.FBX" },
            { "Idle", "res://Assets/Unit/Skeleton/Ani/Skeleton@Idle.FBX" },
            { "Knockback", "res://Assets/Unit/Skeleton/Ani/Skeleton@Knockback.FBX" },
            { "Run", "res://Assets/Unit/Skeleton/Ani/Skeleton@Run.FBX" },
            { "Skill", "res://Assets/Unit/Skeleton/Ani/Skeleton@Skill.FBX" },
            { "Stand", "res://Assets/Unit/Skeleton/Ani/Skeleton@Stand.FBX" },
            { "Walk", "res://Assets/Unit/Skeleton/Ani/Skeleton@Walk.FBX" },
        };

        private static readonly HashSet<string> LoopAnimations = new HashSet<string> { "Idle", "Run", "Walk", "Stand" };
        private static Material skinMaterial;

        public static async ETTask SetupAsync(Node3D unitNode, ResourcesLoaderComponent loader)
        {
            if (unitNode == null || !GodotObject.IsInstanceValid(unitNode))
            {
                return;
            }
            ApplySkinMaterial(unitNode);
            if (unitNode.FindChild("Skeleton3D", true, false) == null)
            {
                return;
            }
            AnimationPlayer player = new AnimationPlayer { Name = "AnimationPlayer" };
            unitNode.AddChild(player);
            player.RootNode = new NodePath("..");
            AnimationLibrary library = new AnimationLibrary();
            player.AddAnimationLibrary("", library);

            foreach (KeyValuePair<string, string> pair in AnimationFiles)
            {
                if (loader == null || !ResourceLoader.Exists(pair.Value))
                {
                    continue;
                }
                PackedScene scene = await loader.LoadPackedSceneAsync(pair.Value);
                if (scene == null)
                {
                    continue;
                }
                Node temp = scene.Instantiate();
                AnimationPlayer sourcePlayer = temp.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
                Animation sourceAnimation = sourcePlayer?.GetAnimation("Take 001");
                if (sourceAnimation != null)
                {
                    Animation animation = sourceAnimation.Duplicate(true) as Animation;
                    if (animation != null)
                    {
                        animation.LoopMode = LoopAnimations.Contains(pair.Key) ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
                        library.AddAnimation(pair.Key, animation);
                    }
                }
                temp.Free();
            }

            if (player.HasAnimation("Idle"))
            {
                player.Play("Idle");
            }
        }

        public static bool HasAnimation(Node3D unitNode, string name)
        {
            AnimationPlayer player = unitNode?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            return player != null && player.HasAnimation(name);
        }

        public static void Play(Node3D unitNode, string name, float speed = 1f, bool restart = false)
        {
            AnimationPlayer player = unitNode?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            if (player == null || !player.HasAnimation(name))
            {
                return;
            }
            player.SpeedScale = speed;
            if (restart && player.CurrentAnimation == name)
            {
                player.Seek(0, true);
                player.Play(name);
            }
            else if (player.CurrentAnimation != name)
            {
                player.Play(name);
            }
            else if (!player.IsPlaying())
            {
                player.Play(name);
            }
        }

        public static void PlayMotion(Node3D unitNode, int motion, float speed = 1f)
        {
            string name = motion switch
            {
                1 => "Idle",
                2 => "Run",
                3 => "Walk",
                _ => "Idle",
            };
            Play(unitNode, name, speed);
        }

        private static void ApplySkinMaterial(Node3D unitNode)
        {
            if (skinMaterial == null)
            {
                StandardMaterial3D material = new StandardMaterial3D
                {
                    AlbedoColor = new Color(0.86f, 0.86f, 0.86f, 1f),
                    Roughness = 0.85f,
                    Metallic = 0.0f,
                };
                string texturePath = "res://Assets/Unit/Skeleton/Texture/Skeleton_D.png";
                if (ResourceLoader.Exists(texturePath))
                {
                    material.AlbedoTexture = ResourceLoader.Load<Texture2D>(texturePath);
                }
                skinMaterial = material;
            }
            foreach (Node child in unitNode.FindChildren("*", "MeshInstance3D", true, false))
            {
                if (child is MeshInstance3D mesh && mesh.Mesh != null)
                {
                    for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
                    {
                        mesh.SetSurfaceOverrideMaterial(i, skinMaterial);
                    }
                }
            }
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
            if (node.FindChild("Skeleton3D", true, false) != null)
            {
                node.Scale = new Vector3(10f, 10f, 10f);
            }
            node.Position = GodotMath.ToGodot(unit.Position);
            node.Quaternion = GodotMath.ToGodot(unit.Rotation);
            await GodotUnitAnimation.SetupAsync(node, loader);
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

    [Event(SceneType.Current)]
    public class MoveStart_PlayGodotRun : AEvent<Scene, MoveStart>
    {
        protected override async ETTask Run(Scene scene, MoveStart args)
        {
            Node3D node = args.Unit.GetComponent<GodotUnitComponent>()?.Node;
            if (node != null && GodotObject.IsInstanceValid(node))
            {
                GodotUnitAnimation.Play(node, "Run", 1f, true);
            }
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.Current)]
    public class MoveStop_PlayGodotIdle : AEvent<Scene, MoveStop>
    {
        protected override async ETTask Run(Scene scene, MoveStop args)
        {
            Node3D node = args.Unit.GetComponent<GodotUnitComponent>()?.Node;
            if (node != null && GodotObject.IsInstanceValid(node))
            {
                GodotUnitAnimation.Play(node, "Idle", 1f, false);
            }
            await ETTask.CompletedTask;
        }
    }
}
