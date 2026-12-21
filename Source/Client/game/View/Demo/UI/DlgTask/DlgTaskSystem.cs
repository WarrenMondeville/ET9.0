using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof (DlgTask))]
    [FriendOf(typeof (TaskInfo))]
    public static class DlgTaskSystem
    {
        public static void RegisterUIEvent(this DlgTask self)
        {
            self.RegisterCloseEvent<DlgTask>(self.View.E_closeButton);
            self.View.E_TasksLoopVerticalScrollRect.AddItemRefreshListener(self.OnTaskItemLoopHandler);
        }

        public static void ShowWindow(this DlgTask self, Entity contextData = null)
        {
            self.Refresh();
        }

        public static void Refresh(this DlgTask self)
        {
            int count = self.Root().GetComponent<TaskComponent>().GetTaskInfoCount();
            self.ScrollItemTasks = self.AddUIScrollItems(self.ScrollItemTasks, count);
            self.View.E_TasksLoopVerticalScrollRect.SetVisible(true, count);
        }

        public static void OnTaskItemLoopHandler(this DlgTask self, Transform trans, int index)
        {
            Scroll_Item_Task scrollItemTask = self.ScrollItemTasks[index].BindTrans(trans);
            TaskInfo taskInfo = self.Root().GetComponent<TaskComponent>().GetTaskInfoByIndex(index);

            TaskConfig taskConfig = TaskConfigCategory.Instance.Get(taskInfo.ConfigId);

            scrollItemTask.E_TaskNameText.SetText(taskConfig.Name);
            scrollItemTask.E_TaskNameText.SetText(taskConfig.Desc);
            scrollItemTask.E_ProgressText.SetText($"{taskInfo.TaskProgress}/{taskConfig.TaskTargetCount}");
            scrollItemTask.E_RewardText.SetText(taskConfig.RewardGoldCount.ToString());
            scrollItemTask.E_ReciveText.SetText(taskInfo.TaskState == (int) TaskState.Complete? "领取奖励" : "未完成");
            scrollItemTask.E_ReciveButton.interactable = taskInfo.TaskState == (int) TaskState.Complete;
            scrollItemTask.E_ReciveButton.AddListenerAsyncWithId(self.OnReciveRewardHandler, taskInfo.ConfigId);
        }

        public static async ETTask OnReciveRewardHandler(this DlgTask self, int id)
        {
            try
            {
                int errorCode = await TaskHelper.GetTaskReward(self.Root(), id);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }

                self.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }
    }
}