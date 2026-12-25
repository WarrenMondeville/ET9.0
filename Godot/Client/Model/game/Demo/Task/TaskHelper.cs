using System;

namespace ET.Client
{
    public static class TaskHelper
    {
        public static async ETTask<int> GetTaskReward(Scene zoneScene, int id)
        {
            TaskInfo taskInfo = zoneScene.GetComponent<TaskComponent>().GetTaskInfoById(id);
            if (taskInfo == null || taskInfo.IsDisposed)
            {
                return ErrorCode.ERR_NoTaskInfoExsit;
            }

            if (!taskInfo.IsTaskState(TaskState.Complete))
            {
                return ErrorCode.ERR_NoTaskCompleted;
            }

            M2C_RecieveTaskreward m2CRecieveTaskreward = null;
            try
            {
                m2CRecieveTaskreward =
                        await zoneScene.GetComponent<ClientSenderComponent>().Call(C2M_RecieveTaskreward.Create().With(__m => { __m.TaskConfigId = id; })) as
                                M2C_RecieveTaskreward;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            await ETTask.CompletedTask;
            return 0;
        }
    }
}