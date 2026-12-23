namespace ET.Client
{
    /// <summary>
    /// 空事件处理器：当某个 WindowID 没有对应的 [AUIEvent] 类时，GetUIEventHandler 返回它，
    /// 让所有调用点（ShowWindow / HideWindow / BeforeUnload / Init…）无需判空也不会抛 NRE。
    /// </summary>
    public sealed class NullAUIEventHandler: IAUIEventHandler
    {
        public static readonly NullAUIEventHandler Instance = new();

        private NullAUIEventHandler()
        {
        }

        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow)
        {
        }

        public void OnInitComponent(UIBaseWindow uiBaseWindow)
        {
        }

        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow)
        {
        }

        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null)
        {
        }

        public void OnHideWindow(UIBaseWindow uiBaseWindow)
        {
        }

        public void BeforeUnload(UIBaseWindow uiBaseWindow)
        {
        }
    }
}
