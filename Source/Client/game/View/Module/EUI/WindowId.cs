namespace ET.Client
{
    /// <summary>
    /// UI 窗口 ID。
    /// 约定（改动时必须三处同步，编译器不会检查）：
    ///   1) 枚举值 WindowID_Xxx
    ///   2) 预制体 Assets/Res/game/Bundles/UI/Dlg/DlgXxx.prefab（由 UIPathComponent + UIComponent 拼路径）
    ///   3) 事件处理类 [AUIEvent(WindowID.WindowID_Xxx)]
    /// 缺预制体会在打开时 Log.Error("UI prefab load failed")；
    /// 缺事件处理类会退化到 NullAUIEventHandler（只打告警，不再抛 NRE）。
    /// </summary>
    public enum WindowID
    {
        WindowID_Invaild = 0,

        /// <summary>预留：通用弹窗。目前既没有 DlgMessageBox.prefab 也没有 AUIEvent，实现前不要使用。</summary>
        WindowID_MessageBox,

        WindowID_Lobby,    //房间界面
        WindowID_Login,     //登录界面
        WindowID_RedDot,   //红点测试界面
        WindowID_Helper,   //提示界面
        WindowID_Server,//区服界面
        WindowID_Roles,//选角界面
        WindowID_Main,//主界面
        WindowID_Loading,//加载界面
        WindowID_RoleInfo,//角色信息
        WindowID_Adventure,//冒险关卡界面
        WindowID_Bag,//背包
        WindowID_ItemProp,
        WindowID_Forge,
        WindowID_Task,
        WindowID_Rank,
        WindowID_Chat,
    }
}
