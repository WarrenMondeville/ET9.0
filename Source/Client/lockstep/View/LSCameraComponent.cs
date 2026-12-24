using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
    /// <summary>
    /// 帧同步战斗摄像机：跟随自己（或回放时按 Tab 切换的）单位。
    /// </summary>
    public partial class LSCameraComponent: Entity, IAwake, ILateUpdate
    {
        // 战斗摄像机
        private Camera camera;

        public Transform Transform;

        public Camera Camera
        {
            get
            {
                return this.camera;
            }
            set
            {
                this.camera = value;
                this.Transform = this.camera.transform;
            }
        }

        private EntityRef<LSUnitView> unitView;

        public LSUnitView MyUnitView
        {
            get
            {
                return this.unitView;
            }
            set
            {
                this.unitView = value;
            }
        }

        public int index;

        public void Awake()
        {
            this.Camera = Camera.main;
            this.Camera.transform.rotation = Quaternion.Euler(new Vector3(20, 0, 0));
        }

        public void LateUpdate()
        {
            // 摄像机每帧更新位置
            Room room = this.GetParent<Room>();
            if (room.IsReplay)
            {
                if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
                {
                    ++this.index;
                    this.unitView = default;
                }
            }

            LSUnitView lsUnit = this.MyUnitView;
            if (lsUnit == null)
            {
                long id = room.IsReplay
                        ? room.PlayerIds[this.index % room.PlayerIds.Count]
                        : room.Root().GetComponent<PlayerComponent>().MyId;
                this.MyUnitView = room.GetComponent<LSUnitViewComponent>().GetChild<LSUnitView>(id);
                lsUnit = this.MyUnitView;
            }

            if (lsUnit == null)
            {
                return;
            }

            Vector3 pos = lsUnit.Transform.position;
            this.Transform.position = new Vector3(pos.x, pos.y + 3, pos.z - 5);
        }
    }
}
