using System.Collections.Generic;
using System;

namespace ET.Client
{
    /// <summary>
    /// 管理所有UI GameObject
    /// </summary>
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class UIEventComponent : Entity,IAwake,IDestroy
    {
        [StaticField]
        public static UIEventComponent Instance { get; set; }
        public readonly Dictionary<WindowID, IAUIEventHandler> UIEventHandlers = new Dictionary<WindowID, IAUIEventHandler>();
        public bool IsClicked { get; set; }

        private void Awake()
        {
            UIEventComponent.Instance = this;
            this.AwakeCore();
        }

        private void Destroy()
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

        public IAUIEventHandler GetUIEventHandler(WindowID windowID)
        {
            if (this.UIEventHandlers.TryGetValue(windowID, out IAUIEventHandler handler))
            {
                return handler;
            }
            Log.Error($"windowId : {windowID} is not have any uiEvent");
            return null;
        }

        public void SetUIClicked(bool isClicked)
        {
            this.IsClicked = isClicked;
        }

        public class UIEventComponent_AwakeSystem: AwakeSystem<UIEventComponent>
        {
            protected override void Awake(UIEventComponent self)
            {
                self.Awake();
            }
        }

        public class UIEventComponent_DestroySystem: DestroySystem<UIEventComponent>
        {
            protected override void Destroy(UIEventComponent self)
            {
                self.Destroy();
            }
        }
    }
}