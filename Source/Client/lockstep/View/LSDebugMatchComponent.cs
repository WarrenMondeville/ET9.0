using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
    /// <summary>
    /// 帧同步调试入口：登录后按 M 发起匹配，走完整的 Match → Room → 帧同步流程。
    /// 这是移植 demo 用的临时入口，接正式 UI 时删除本组件即可（见 Book/1.1运行指南.md 的说明）。
    /// </summary>
    public partial class LSDebugMatchComponent: Entity, IAwake, IUpdate, IDestroy
    {
        private bool matching;

        public void Awake()
        {
            Log.Warning("[LSDebug] 帧同步调试入口已挂载：登录后按 M 发起匹配");
        }

        public void Destroy()
        {
        }

        public void Update()
        {
            if (this.matching)
            {
                return;
            }

            if (Keyboard.current == null || !Keyboard.current.mKey.wasPressedThisFrame)
            {
                return;
            }

            Scene root = this.GetParent<Scene>();
            if (root.GetComponent<Room>() != null)
            {
                Log.Info("[LSDebug] 已经在帧同步房间里");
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
}
