using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[FriendOf(typeof(TaskInfo))]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgTask :Entity,IAwake,IUILogic
	{

		public DlgTaskViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgTaskViewComponent>();}

		public Dictionary<int, Scroll_Item_Task> ScrollItemTasks { get; set; } = new();

		public void RegisterUIEvent()
		{
		    this.RegisterCloseEvent<DlgTask>(this.View.E_closeButton);
		    this.View.E_TasksLoopVerticalScrollRect.AddItemRefreshListener(this.OnTaskItemLoopHandler);
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.Refresh();
		}

		public void Refresh()
		{
		    int count = this.Root().GetComponent<TaskComponent>().GetTaskInfoCount();
		    this.ScrollItemTasks = this.AddUIScrollItems(this.ScrollItemTasks, count);
		    this.View.E_TasksLoopVerticalScrollRect.SetVisible(true, count);
		}

		public void OnTaskItemLoopHandler(Transform trans, int index)
		{
		    Scroll_Item_Task scrollItemTask = this.ScrollItemTasks[index].BindTrans(trans);
		    TaskInfo taskInfo = this.Root().GetComponent<TaskComponent>().GetTaskInfoByIndex(index);

		    TaskConfig taskConfig = TaskConfigCategory.Instance.Get(taskInfo.ConfigId);

		    scrollItemTask.E_TaskNameText.SetText(taskConfig.Name);
		    scrollItemTask.E_TaskNameText.SetText(taskConfig.Desc);
		    scrollItemTask.E_ProgressText.SetText($"{taskInfo.TaskProgress}/{taskConfig.TaskTargetCount}");
		    scrollItemTask.E_RewardText.SetText(taskConfig.RewardGoldCount.ToString());
		    scrollItemTask.E_ReciveText.SetText(taskInfo.TaskState == (int) TaskState.Complete? "领取奖励" : "未完成");
		    scrollItemTask.E_ReciveButton.interactable = taskInfo.TaskState == (int) TaskState.Complete;
		    scrollItemTask.E_ReciveButton.AddListenerAsyncWithId(this.OnReciveRewardHandler, taskInfo.ConfigId);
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
		        Log.Error(e.ToString());
		    }
		}
	}
}
