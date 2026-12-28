using Cysharp.Threading.Tasks;
using System;
using Lemon.EventType;

namespace Lemon.Client
{
    [Event(SceneType.StateSync)]
    public class UpdateChatInfoEvent_RefreshUI : AEvent<Scene, UpdateChatInfo>
    {
        protected override async UniTask Run(Scene scene, UpdateChatInfo a)
        {
            UINode ui = a.ClientScene.GetNode<UINode>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_Chat))
            {
                ui.GetDlgLogic<DlgChat>(true)?.Refresh();
            }
            await UniTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class LoginFinish_CreateLobbyUI : AEvent<Scene, Lemon.EventType.LoginFinish>
    {
        protected override async UniTask Run(Scene scene, Lemon.EventType.LoginFinish a)
        {
            UINode ui = a.ClientScene.GetNode<UINode>();
            ui.HideWindow(WindowID.WindowID_Login);
            await ui.ShowWindowAsync(WindowID.WindowID_Lobby);
        }
    }

    [Event(SceneType.StateSync)]
    public class MakeQueueOverEvent_ShowRedDot : AEvent<Scene, MakeQueueOver>
    {
        protected override async UniTask Run(Scene scene, MakeQueueOver a)
        {
            ForgeNode forge = a.ClientScene.GetNode<ForgeNode>();
            if (forge != null && forge.IsExistMakeQueueOver())
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Forge");
            }
            else if (RedDotHelper.IsLogicAlreadyShow(a.ClientScene, "Forge"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Forge");
            }
            await UniTask.CompletedTask;
        }
    }

    [Event(SceneType.StateSync)]
    public class UpdateTaskInfoEvent_ShowRedDot : AEvent<Scene, UpdateTaskInfo>
    {
        protected override async UniTask Run(Scene scene, UpdateTaskInfo a)
        {
            TaskNode task = a.ClientScene.GetNode<TaskNode>();
            if (task != null && task.IsExistTaskComplete())
            {
                RedDotHelper.ShowRedDotNode(a.ClientScene, "Task");
            }
            else if (RedDotHelper.IsLogicAlreadyShow(a.ClientScene, "Task"))
            {
                RedDotHelper.HideRedDotNode(a.ClientScene, "Task");
            }
            UINode ui = a.ClientScene.GetNode<UINode>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_Task))
            {
                ui.GetDlgLogic<DlgTask>(true)?.Refresh();
            }
            await UniTask.CompletedTask;
        }
    }

    [NumericWatcher(SceneType.StateSync, NumericType.Exp)]
    public class NumericWatcher_AddExp : INumericWatcher
    {
        public void Run(Unit unit, NumbericChange args)
        {
            NumericNode numericNode = unit.GetNode<NumericNode>();
            if (numericNode == null)
            {
                return;
            }

            if (args.NumericType == NumericType.Exp)
            {
                int unitLevel = numericNode.GetAsInt(NumericType.Level);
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

            UINode ui = unit.Root().GetNode<UINode>();
            if (ui != null && ui.IsWindowVisible(WindowID.WindowID_RoleInfo))
            {
                ui.GetDlgLogic<DlgRoleInfo>(true)?.Refresh();
            }
        }
    }
}
