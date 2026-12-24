using TrueSync;
using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 帧同步操作输入（WASD），把方向写进 LSClientUpdater.Input。
    /// </summary>
    public partial class LSOperaComponent: Entity, IAwake, IUpdate
    {
        public void Awake()
        {
        }

        public void Update()
        {
            TSVector2 v = new();
            if (Input.GetKey(KeyCode.W))
            {
                v.y += 1;
            }

            if (Input.GetKey(KeyCode.A))
            {
                v.x -= 1;
            }

            if (Input.GetKey(KeyCode.S))
            {
                v.y -= 1;
            }

            if (Input.GetKey(KeyCode.D))
            {
                v.x += 1;
            }

            LSClientUpdater lsClientUpdater = this.GetParent<Room>().GetComponent<LSClientUpdater>();
            if (lsClientUpdater == null)
            {
                return;
            }

            lsClientUpdater.Input.V = v.normalized;
        }
    }
}
