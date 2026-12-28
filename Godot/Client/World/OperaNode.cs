using Cysharp.Threading.Tasks;
using Godot;
using Unity.Mathematics;

namespace Lemon.Client
{
    public partial class OperaNode : Entity, IAwake, IUpdate
    {
        public float3 ClickPoint;
        private bool rightWasPressed;
        private bool tWasPressed;

        public void Awake()
        {
        }

        public void Update()
        {
            GlobalNode global = this.Root().GetNode<GlobalNode>();
            if (global == null || global.SceneRoot == null)
            {
                return;
            }
            Viewport viewport = global.SceneRoot.GetViewport();
            if (viewport == null)
            {
                return;
            }

            bool rightDown = Input.IsMouseButtonPressed(MouseButton.Right);
            if (rightDown && !this.rightWasPressed)
            {
                this.HandleRightClick(viewport);
            }
            this.rightWasPressed = rightDown;

            bool tDown = Input.IsKeyPressed(Key.T);
            if (tDown && !this.tWasPressed)
            {
                ClientSenderNode sender = this.Root().GetNode<ClientSenderNode>();
                if (sender != null)
                {
                    sender.Call(C2M_TransferMap.Create()).Forget();
                }
            }
            this.tWasPressed = tDown;
        }

        private void HandleRightClick(Viewport viewport)
        {
            Camera3D camera = viewport.GetCamera3D();
            if (camera == null)
            {
                return;
            }
            Vector2 mouse = viewport.GetMousePosition();
            Vector3 origin = camera.ProjectRayOrigin(mouse);
            Vector3 direction = camera.ProjectRayNormal(mouse);
            if (Mathf.Abs(direction.Y) < 0.0001f)
            {
                return;
            }

            float t = -origin.Y / direction.Y;
            if (t <= 0)
            {
                return;
            }

            Vector3 hit = origin + direction * t;
            float3 etPoint = GodotMath.ToLemon(hit);
            this.ClickPoint = etPoint;

            ClientSenderNode sender = this.Root().GetNode<ClientSenderNode>();
            if (sender == null)
            {
                return;
            }
            C2M_PathfindingResult message = C2M_PathfindingResult.Create();
            message.Position = etPoint;
            sender.Send(message);
        }
    }
}
