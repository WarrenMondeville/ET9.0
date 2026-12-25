using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgTask : Entity, IUILogic
    {
        public DlgTaskViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgTaskViewComponent>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgTask>(this.View.CloseButton);
            this.View.TaskList.Configure("res://Assets/UI/Items/Item_Task.tscn", minWidth: 560, minHeight: 110);
            this.View.TaskList.AddItemRefreshListener(this.OnTaskItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
        }

        public void Refresh()
        {
            int count = this.Root().GetComponent<TaskComponent>().GetTaskInfoCount();
            this.View.TaskList.SetVisible(true, count);
        }

        public void OnTaskItemLoopHandler(Control item, int index)
        {
            TaskInfo taskInfo = this.Root().GetComponent<TaskComponent>().GetTaskInfoByIndex(index);
            if (taskInfo == null)
            {
                return;
            }
            TaskConfig taskConfig = TaskConfigCategory.Instance.Get(taskInfo.ConfigId);
            if (taskConfig == null)
            {
                return;
            }
            item.Find<Label>("E_TaskName")?.SetText(taskConfig.Name);
            item.Find<Label>("E_Des")?.SetText(taskConfig.Desc);
            item.Find<Label>("E_Progress")?.SetText($"{taskInfo.TaskProgress}/{taskConfig.TaskTargetCount}");
            item.Find<Label>("E_Reward")?.SetText($"奖励:{taskConfig.RewardGoldCount}");
            BaseButton recive = item.Find<BaseButton>("E_Recive");
            if (recive != null)
            {
                bool isComplete = taskInfo.TaskState == (int)TaskState.Complete;
                recive.SetText(isComplete ? "领取奖励" : "未完成");
                recive.Disabled = !isComplete;
                recive.AddListenerAsync(() => this.OnReciveRewardHandler(taskInfo.ConfigId));
            }
        }

        public async ETTask OnReciveRewardHandler(int id)
        {
            try
            {
                int errorCode = await TaskHelper.GetTaskReward(this.Root(), id);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
