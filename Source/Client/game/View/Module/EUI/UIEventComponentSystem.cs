using System;

namespace ET.Client
{
    [FriendOf(typeof(UIEventComponent))]
    public class UIEventComponentAwakeSystem : AwakeSystem<UIEventComponent>
    {
        protected override void Awake(UIEventComponent self)
        {
            UIEventComponent.Instance = self;
            self.Awake();
        }
    }
    
    [FriendOf(typeof(UIEventComponent))]
    public class UIEventComponentDestroySystem : DestroySystem<UIEventComponent>
    {
        protected override void Destroy(UIEventComponent self)
        {
            self.UIEventHandlers.Clear();
            self.IsClicked = false;
            UIEventComponent.Instance = null;
        }
    }
    
    [FriendOf(typeof(UIEventComponent))]
    public static class UIEventComponentSystem
    {
        public static void Awake(this UIEventComponent self)
        {
            self.UIEventHandlers.Clear();
            var uiEvents = CodeTypes.Instance.GetTypes(typeof (AUIEventAttribute));
            foreach (Type v in uiEvents)
            {
                AUIEventAttribute attr = v.GetCustomAttributes(typeof (AUIEventAttribute), false)[0] as AUIEventAttribute;
                self.UIEventHandlers.Add(attr.WindowID, Activator.CreateInstance(v) as IAUIEventHandler);
            }
        }
        
        public static IAUIEventHandler GetUIEventHandler(this UIEventComponent self,WindowID windowID)
        {
            if (self.UIEventHandlers.TryGetValue(windowID, out IAUIEventHandler handler))
            {
                return handler;
            }
            Log.Error($"windowId : {windowID} is not have any uiEvent");
            return null;
        }

        public static void SetUIClicked(this UIEventComponent self, bool isClicked)
        {
            self.IsClicked = isClicked;
        }
    }
}