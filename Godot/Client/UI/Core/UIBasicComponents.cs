using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class UIEventComponent : Entity, IAwake, IDestroy
    {
        public static UIEventComponent Instance { get; set; }
        public readonly Dictionary<WindowID, IAUIEventHandler> UIEventHandlers = new Dictionary<WindowID, IAUIEventHandler>();
        public bool IsClicked { get; set; }

        public void Awake()
        {
            UIEventComponent.Instance = this;
            this.UIEventHandlers.Clear();
            var uiEvents = CodeTypes.Instance.GetTypes(typeof (AUIEventAttribute));
            foreach (Type v in uiEvents)
            {
                AUIEventAttribute attr = v.GetCustomAttributes(typeof (AUIEventAttribute), false)[0] as AUIEventAttribute;
                this.UIEventHandlers[attr.WindowID] = Activator.CreateInstance(v) as IAUIEventHandler;
            }
        }

        public void Destroy()
        {
            this.UIEventHandlers.Clear();
            this.IsClicked = false;
            UIEventComponent.Instance = null;
        }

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

    public partial class UIBaseWindow : Entity, IAwake
    {
        public bool IsPreLoad
        {
            get { return this.Root != null && GodotObject.IsInstanceValid(this.Root); }
        }

        public Control Root { get; set; }

        public Control uiTransform
        {
            get { return this.Root; }
        }

        public WindowID WindowID
        {
            get { return this.m_windowID; }
            set { this.m_windowID = value; }
        }

        public WindowID m_preWindowID = WindowID.WindowID_Invaild;
        public WindowID m_windowID = WindowID.WindowID_Invaild;
        public WindowCoreData WindowData { get; set; }

        public void Awake()
        {
            this.WindowData = this.AddChild<WindowCoreData>();
        }

        public void SetRoot(Control rootControl)
        {
            if (rootControl == null)
            {
                Log.Error($"uibaseWindows {this.WindowID} root is null");
                return;
            }
            this.Root = rootControl;
        }

        public void DestroyWindowNode()
        {
            if (this.Root != null && GodotObject.IsInstanceValid(this.Root))
            {
                this.Root.QueueFree();
            }
            this.Root = null;
        }
    }
}
