using TrueSync;
using UnityEngine;
using UnityEngine.InputSystem;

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
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.wKey.isPressed)
            {
                v.y += 1;
            }

            if (keyboard != null && keyboard.aKey.isPressed)
            {
                v.x -= 1;
            }

            if (keyboard != null && keyboard.sKey.isPressed)
            {
                v.y -= 1;
            }

            if (keyboard != null && keyboard.dKey.isPressed)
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
