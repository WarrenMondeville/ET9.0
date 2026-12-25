using System;

namespace ET.Client
{
    public enum UIWindowType
    {
        Normal,
        Fixed,
        PopUp,
        Other,
    }

    public class WindowCoreData : Entity
    {
        public UIWindowType windowType = UIWindowType.Normal;
    }

    public class ShowWindowData : Entity
    {
        public Entity contextData { get; set; }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class AUIEventAttribute : BaseAttribute
    {
        public WindowID WindowID { get; }

        public AUIEventAttribute(WindowID windowID)
        {
            this.WindowID = windowID;
        }
    }

    public interface IAUIEventHandler
    {
        void OnInitWindowCoreData(UIBaseWindow uiBaseWindow);
        void OnInitComponent(UIBaseWindow uiBaseWindow);
        void OnRegisterUIEvent(UIBaseWindow uiBaseWindow);
        void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null);
        void OnHideWindow(UIBaseWindow uiBaseWindow);
        void BeforeUnload(UIBaseWindow uiBaseWindow);
    }

    public sealed class NullAUIEventHandler : IAUIEventHandler
    {
        public static readonly NullAUIEventHandler Instance = new();

        private NullAUIEventHandler()
        {
        }

        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public interface IUILogic
    {
    }

    public interface IUIScrollItem
    {
    }
}
