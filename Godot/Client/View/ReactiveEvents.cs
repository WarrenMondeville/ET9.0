using System;
using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class UpdateChatInfoEvent_RefreshUI : AEvent<Scene, UpdateChatInfo>
    {
        protected override async ETTask Run(Scene scene, UpdateChatInfo a)
        {
            UIComponent ui = a.ClientScene.GetComponent<UIComponent>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_Chat))
            {
                ui.GetDlgLogic<DlgChat>(true)?.Refresh();
            }
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class LoginFinish_CreateLobbyUI : AEvent<Scene, ET.EventType.LoginFinish>
    {
        protected override async ETTask Run(Scene scene, ET.EventType.LoginFinish a)
        {
            UIComponent ui = a.ClientScene.GetComponent<UIComponent>();
            ui.HideWindow(WindowID.WindowID_Login);
            await ui.ShowWindowAsync(WindowID.WindowID_Lobby);
        }
    }

    [Event(SceneType.StateSync)]
    public class MakeQueueOverEvent_ShowRedDot : AEvent<Scene, MakeQueueOver>
    {
        protected override async ETTask Run(Scene scene, MakeQueueOver a)
        {
            ForgeComponent forge = a.ClientScene.GetComponent<ForgeComponent>();
            if (forge != null && forge.IsExistMakeQueueOver())
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Forge");
            }
            else if (RedDotHelper.IsLogicAlreadyShow(a.ClientScene, "Forge"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Forge");
            }
            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class UpdateTaskInfoEvent_ShowRedDot : AEvent<Scene, UpdateTaskInfo>
    {
        protected override async ETTask Run(Scene scene, UpdateTaskInfo a)
        {
            TaskComponent task = a.ClientScene.GetComponent<TaskComponent>();
            if (task != null && task.IsExistTaskComplete())
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Task");
            }
            else if (RedDotHelper.IsLogicAlreadyShow(a.ClientScene, "Task"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Task");
            }
            UIComponent ui = a.ClientScene.GetComponent<UIComponent>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_Task))
            {
                ui.GetDlgLogic<DlgTask>(true)?.Refresh();
            }
            await ETTask.CompletedTask;
        }
    }

    [NumericWatcher(SceneType.StateSync, NumericType.Exp)]
    public class NumericWatcher_AddExp : INumericWatcher
    {
        public void Run(Unit unit, NumbericChange args)
        {
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            if (numericComponent == null)
            {
                return;
            }

            if (args.NumericType == NumericType.Exp)
            {
                int unitLevel = numericComponent.GetAsInt(NumericType.Level);
                if (PlayerLevelConfigCategory.Instance.Contain(unitLevel))
                {
                    long needExp = PlayerLevelConfigCategory.Instance.Get(unitLevel).NeedExp;
                    if (args.New >= needExp)
                    {
                        RedDotHelper.ShowRedDotNode(unit.Root(), "UpLevelButton");
                    }
                    else
                    {
                        RedDotHelper.HideRedDotNode(unit.Root(), "UpLevelButton");
                    }
                }
            }

            if (args.NumericType == NumericType.AttributePoint)
            {
                if (args.New > 0)
                {
                    RedDotHelper.ShowRedDotNode(unit.Root(), "AddAttribute");
                }
                else
                {
                    RedDotHelper.HideRedDotNode(unit.Root(), "AddAttribute");
                }
            }

            UIComponent ui = unit.Root().GetComponent<UIComponent>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_RoleInfo))
            {
                ui.GetDlgLogic<DlgRoleInfo>(true)?.Refresh();
            }
        }
    }
}
