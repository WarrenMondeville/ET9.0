using System;
using System.Collections.Generic;
using ET.GodotClient;
using Godot;
using TrueSync;

namespace ET.Client
{
    public enum LSMotionType
    {
        None,
        Idle,
        Run,
    }

    [Event(SceneType.StateSync)]
    public class AppStartInitFinish_AddLSDebugMatch : AEvent<Scene, EventType.AppStartInitFinish>
    {
        protected override async ETTask Run(Scene root, EventType.AppStartInitFinish args)
        {
            if (root.GetComponent<LSDebugMatchComponent>() == null)
            {
                root.AddComponent<LSDebugMatchComponent>();
            }
            await ETTask.CompletedTask;
        }
    }

    public partial class LSDebugMatchComponent : Entity, IAwake, IUpdate, IDestroy
    {
        private bool matching;
        private bool mWasPressed;

        public void Awake()
        {
            Log.Info("[LSDebug] 帧同步调试入口已挂载：进入地图后按 M 发起匹配");
        }

        public void Destroy()
        {
        }

        public void Update()
        {
            bool mDown = Input.IsKeyPressed(Key.M);
            bool pressed = mDown && !this.mWasPressed;
            this.mWasPressed = mDown;
            if (!pressed || this.matching)
            {
                return;
            }

            Scene root = this.GetParent<Scene>();
            if (root.GetComponent<Room>() != null)
            {
                return;
            }
            PlayerComponent playerComponent = root.GetComponent<PlayerComponent>();
            if (root.GetComponent<ClientSenderComponent>() == null || playerComponent == null || playerComponent.MyId == 0)
            {
                Log.Warning("[LSDebug] 还没有登录，先登录再按 M");
                return;
            }

            this.matching = true;
            this.MatchAsync(root).NoContext();
        }

        private async ETTask MatchAsync(Scene root)
        {
            try
            {
                await EnterMapHelper.Match(root.Fiber);
            }
            finally
            {
                this.matching = false;
            }
        }
    }

    [Event(SceneType.StateSync)]
    public class LSSceneChangeStart_LoadScene : AEvent<Scene, LSSceneChangeStart>
    {
        protected override async ETTask Run(Scene root, LSSceneChangeStart args)
        {
            try
            {
                Room room = args.Room;
                if (room == null)
                {
                    return;
                }
                await GodotSceneService.ChangeSceneAsync(root.GetComponent<ResourcesLoaderComponent>(), room.Name);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [Event(SceneType.StateSync)]
    public class LSSceneInitFinish_AddComponents : AEvent<Scene, LSSceneInitFinish>
    {
        protected override async ETTask Run(Scene root, LSSceneInitFinish args)
        {
            Room room = root.GetComponent<Room>();
            if (room == null)
            {
                return;
            }
            await room.AddComponent<LSUnitViewComponent>().InitAsync();
            room.AddComponent<LSCameraComponent>();
            if (!room.IsReplay)
            {
                room.AddComponent<LSOperaComponent>();
            }
        }
    }

    public static class GodotLockstepMath
    {
        public static Vector3 ToGodot(TSVector v)
        {
            return new Vector3((float)v.x, (float)v.y, -(float)v.z);
        }

        public static Vector3 ToGodot(TSVector2 v)
        {
            return new Vector3((float)v.x, 0, -(float)v.y);
        }

        public static Quaternion ToGodot(TSQuaternion q)
        {
            float x = (float)q.x;
            float y = (float)q.y;
            float z = (float)q.z;
            float w = (float)q.w;
            if (x == 0f && y == 0f && z == 0f && w == 0f)
            {
                return Quaternion.Identity;
            }
            return new Quaternion(-x, -y, z, w).Normalized();
        }
    }

    public partial class LSUnitViewComponent : Entity, IAwake, IDestroy
    {
        public EntityRef<LSUnitView> myUnitView;

        public void Awake()
        {
        }

        public void Destroy()
        {
        }

        public async ETTask InitAsync()
        {
            Room room = this.GetParent<Room>();
            EntityRef<Room> roomRef = room;
            LSUnitComponent lsUnitComponent = room.LSWorld.GetComponent<LSUnitComponent>();
            Scene root = this.Root();
            ResourcesLoaderComponent loader = root.GetComponent<ResourcesLoaderComponent>();
            GlobalComponent global = root.GetComponent<GlobalComponent>();

            PackedScene prefab = null;
            const string unitScenePath = "res://Assets/Unit/Unit.tscn";
            if (ResourceLoader.Exists(unitScenePath))
            {
                prefab = await loader.LoadPackedSceneAsync(unitScenePath);
            }

            foreach (long playerId in room.PlayerIds)
            {
                LSUnit lsUnit = lsUnitComponent.GetChild<LSUnit>(playerId);
                if (lsUnit == null)
                {
                    continue;
                }

                room = roomRef;
                Node3D unitNode;
                if (prefab != null)
                {
                    unitNode = prefab.Instantiate<Node3D>();
                }
                else
                {
                    unitNode = new Node3D();
                    unitNode.AddChild(new MeshInstance3D
                    {
                        Mesh = new CapsuleMesh { Radius = 0.45f, Height = 1.8f },
                        Position = new Vector3(0, 0.9f, 0),
                    });
                }
                global.UnitRoot.AddChild(unitNode);
                unitNode.Name = $"LSUnit_{lsUnit.Id}";
                unitNode.Position = GodotLockstepMath.ToGodot(lsUnit.Position);
                unitNode.Quaternion = GodotLockstepMath.ToGodot(lsUnit.Rotation);

                LSUnitView view = this.AddChildWithId<LSUnitView, Node3D>(lsUnit.Id, unitNode);
                view.AddComponent<LSAnimatorComponent>();
            }
        }
    }

    public partial class LSUnitView : Entity, IAwake<Node3D>, IUpdate, ILSRollback
    {
        public Node3D Node { get; set; }
        public Node3D Transform => this.Node;
        public EntityRef<LSUnit> Unit;
        public Vector3 Position;
        public Quaternion Rotation;
        public float totalTime;
        public float t;

        public void Awake(Node3D node)
        {
            this.Node = node;
        }

        public void LSRollback()
        {
            LSUnit unit = this.GetUnit();
            if (unit == null)
            {
                return;
            }
            this.Position = GodotLockstepMath.ToGodot(unit.Position);
            this.Rotation = GodotLockstepMath.ToGodot(unit.Rotation);
            this.t = 0;
            this.totalTime = 0;
        }

        public void Update()
        {
            LSUnit unit = this.GetUnit();
            if (unit == null || this.Node == null || !GodotObject.IsInstanceValid(this.Node))
            {
                return;
            }

            Vector3 unitPos = GodotLockstepMath.ToGodot(unit.Position);
            const float speed = 6f;
            if (unitPos != this.Position)
            {
                float distance = (unitPos - this.Position).Length();
                this.totalTime = distance / speed;
                this.t = 0;
                this.Position = unitPos;
                this.Rotation = GodotLockstepMath.ToGodot(unit.Rotation);
            }

            this.t += GodotBootstrap.FrameDelta;
            this.Node.Quaternion = this.Node.Quaternion.Slerp(this.Rotation, this.Rotation == Quaternion.Identity ? 1f : Mathf.Clamp(this.t / 0.1f, 0f, 1f));
            if (this.totalTime > 0)
            {
                this.Node.Position = this.Node.Position.Lerp(this.Position, Mathf.Clamp(GodotBootstrap.FrameDelta / this.totalTime, 0f, 1f));
            }
            else
            {
                this.Node.Position = this.Position;
            }
        }

        private LSUnit GetUnit()
        {
            LSUnit unit = this.Unit;
            if (unit != null)
            {
                return unit;
            }
            LSWorld lsWorld = (this.IScene as Room)?.LSWorld;
            LSUnitComponent lsUnitComponent = lsWorld?.GetComponent<LSUnitComponent>();
            if (lsUnitComponent == null)
            {
                return null;
            }
            this.Unit = lsUnitComponent.GetChild<LSUnit>(this.Id);
            return this.Unit;
        }
    }

    public partial class LSCameraComponent : Entity, IAwake, ILateUpdate
    {
        private Camera3D camera;
        public Node3D Transform => this.camera;
        public EntityRef<LSUnitView> unitView;
        public int index;
        private bool tabWasPressed;

        public void Awake()
        {
            GlobalComponent global = GlobalComponent.Instance;
            this.camera = global?.SceneRoot?.GetViewport()?.GetCamera3D();
            if (this.camera != null)
            {
                this.camera.RotationDegrees = new Vector3(-20, 0, 0);
            }
        }

        public void LateUpdate()
        {
            Room room = this.GetParent<Room>();
            if (room == null || this.camera == null || !GodotObject.IsInstanceValid(this.camera))
            {
                return;
            }
            if (room.IsReplay)
            {
                bool tabDown = Input.IsKeyPressed(Key.Tab);
                if (tabDown && !this.tabWasPressed)
                {
                    this.index++;
                    this.unitView = default;
                }
                this.tabWasPressed = tabDown;
            }

            LSUnitView lsUnit = this.unitView;
            if (lsUnit == null || lsUnit.Node == null || !GodotObject.IsInstanceValid(lsUnit.Node))
            {
                long id = room.IsReplay && room.PlayerIds.Count > 0
                        ? room.PlayerIds[this.index % room.PlayerIds.Count]
                        : room.Root().GetComponent<PlayerComponent>().MyId;
                LSUnitView view = room.GetComponent<LSUnitViewComponent>()?.GetChild<LSUnitView>(id);
                this.unitView = view;
                lsUnit = view;
            }
            if (lsUnit == null || lsUnit.Node == null)
            {
                return;
            }
            Vector3 pos = lsUnit.Node.Position;
            this.camera.Position = new Vector3(pos.X, pos.Y + 8f, pos.Z + 8f);
            this.camera.LookAt(new Vector3(pos.X, pos.Y + 1f, pos.Z), Vector3.Up);
        }
    }

    public partial class LSOperaComponent : Entity, IAwake, IUpdate
    {
        public void Awake()
        {
        }

        public void Update()
        {
            Vector2 v = new Vector2(
                (Input.IsKeyPressed(Key.D) ? 1f : 0f) - (Input.IsKeyPressed(Key.A) ? 1f : 0f),
                (Input.IsKeyPressed(Key.W) ? 1f : 0f) - (Input.IsKeyPressed(Key.S) ? 1f : 0f));
            LSClientUpdater lsClientUpdater = this.GetParent<Room>().GetComponent<LSClientUpdater>();
            if (lsClientUpdater == null)
            {
                return;
            }
            if (v.LengthSquared() > 0.001f)
            {
                v = v.Normalized();
                lsClientUpdater.Input.V = new TSVector2(FP.FromFloat(v.X), FP.FromFloat(v.Y));
            }
            else
            {
                lsClientUpdater.Input.V = TSVector2.zero;
            }
        }
    }

    /// <summary>Godot 版帧同步动画驱动：当前用占位 Capsule 表现，接口与 Unity 版保持兼容。</summary>
    public partial class LSAnimatorComponent : Entity, IAwake, IDestroy
    {
        public LSMotionType MotionType;
        public float MontionSpeed;
        public bool isStop;

        public void Awake()
        {
        }

        public void Destroy()
        {
        }

        public bool HasParameter(string parameter) => false;
        public void PlayInTime(LSMotionType motionType, float time) { }
        public void Play(LSMotionType motionType, float motionSpeed = 1f) { }
        public float AnimationTime(LSMotionType motionType) => 0.1f;
        public void PauseAnimator() { this.isStop = true; }
        public void RunAnimator() { this.isStop = false; }
        public void SetBoolValue(string name, bool state) { }
        public void SetFloatValue(string name, float state) { }
        public void SetIntValue(string name, int value) { }
        public void SetTrigger(string name) { }
        public void SetAnimatorSpeed(float speed) { }
        public void ResetAnimatorSpeed() { }
    }
}
