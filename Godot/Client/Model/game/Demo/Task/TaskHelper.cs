using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    public static class TaskHelper
    {
        public static async UniTask<int> GetTaskReward(Scene zoneScene, int id)
        {
            TaskInfo taskInfo = zoneScene.GetNode<TaskNode>().GetTaskInfoById(id);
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
                        await zoneScene.GetNode<ClientSenderNode>().Call(C2M_RecieveTaskreward.Create().With(__m => { __m.TaskConfigId = id; })) as
                                M2C_RecieveTaskreward;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            await UniTask.CompletedTask;
            return 0;
        }
    }
}