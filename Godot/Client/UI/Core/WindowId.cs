namespace Lemon.Client
{
    /// <summary>
    /// UI 窗口 ID。约定：枚举值 WindowID_Xxx、窗口场景 Assets/UI/Dlg/DlgXxx.tscn、事件处理类 [AUIEvent(WindowID_Xxx)] 三处保持一致。
    /// </summary>
    public enum WindowID
    {
        WindowID_Invaild = 0,
        WindowID_MessageBox,
        WindowID_Lobby,
        WindowID_Login,
        WindowID_RedDot,
        WindowID_Helper,
        WindowID_Server,
        WindowID_Roles,
        WindowID_Main,
        WindowID_Loading,
        WindowID_RoleInfo,
        WindowID_Adventure,
        WindowID_Bag,
        WindowID_ItemProp,
        WindowID_Forge,
        WindowID_Task,
        WindowID_Rank,
        WindowID_Chat,
    }
}
