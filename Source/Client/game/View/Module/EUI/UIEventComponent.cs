using System.Collections.Generic;
using System;

namespace ET.Client
{
    /// <summary>
    /// 管理所有UI GameObject
    /// </summary>
    public partial class UIEventComponent : Entity,IAwake,IDestroy
    {
        public static UIEventComponent Instance { get; set; }
        public readonly Dictionary<WindowID, IAUIEventHandler> UIEventHandlers = new Dictionary<WindowID, IAUIEventHandler>();
        public bool IsClicked { get; set; }

        public void Awake()
        {
            UIEventComponent.Instance = this;
            this.AwakeCore();
        }

        public void Destroy()
        {
            this.UIEventHandlers.Clear();
            this.IsClicked = false;
            UIEventComponent.Instance = null;
        }

        public void AwakeCore()
        {
            this.UIEventHandlers.Clear();
            var uiEvents = CodeTypes.Instance.GetTypes(typeof (AUIEventAttribute));
            foreach (Type v in uiEvents)
            {
                AUIEventAttribute attr = v.GetCustomAttributes(typeof (AUIEventAttribute), false)[0] as AUIEventAttribute;
                this.UIEventHandlers.Add(attr.WindowID, Activator.CreateInstance(v) as IAUIEventHandler);
            }
        }

        /// <summary>
        /// 取窗口的事件处理器。未注册时返回空实现并记录告警，调用方可以无条件解引用
        /// （直接返回 null 会在 RealShowWindow 等 7 处调用点触发 NullReferenceException）。
        /// </summary>
        public IAUIEventHandler GetUIEventHandler(WindowID windowID)
        {
            if (this.UIEventHandlers.TryGetValue(windowID, out IAUIEventHandler handler))
            {
                return handler;
            }
            Log.Warning($"windowId : {windowID} is not have any uiEvent, use empty handler");
            return NullAUIEventHandler.Instance;
        }

        public void SetUIClicked(bool isClicked)
        {
            this.IsClicked = isClicked;
        }


    }
}