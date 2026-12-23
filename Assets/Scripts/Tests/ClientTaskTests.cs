using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 任务状态机（客户端侧）。
    ///
    /// <see cref="TaskInfo.UpdateProgress"/> 的口径完全由配表决定：
    /// TaskConfig.Type → TaskActionConfig.Type → 累加 / 覆盖。
    /// 弄反了就是"任务进度越做越大"或"进度永远只有最后一次"，而且不报错。
    /// </summary>
    public class ClientTaskTests: ClientTestBase
    {
        /// <summary>Type=1 → TaskActionConfig 1 → TaskProgressType.Update（覆盖）；目标 2。</summary>
        private const int OverwriteTaskId = 1;

        /// <summary>Type=2 → TaskActionConfig 2 → TaskProgressType.Add（累加）；目标 1。</summary>
        private const int AddTaskId = 1001;

        [Test]
        public void TaskInfo_Awake_SetsDoingStateWithZeroProgress()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(OverwriteTaskId);

            Assert.AreEqual(OverwriteTaskId, taskInfo.ConfigId);
            Assert.AreEqual((int) TaskState.Doing, taskInfo.TaskState);
            Assert.AreEqual(0, taskInfo.TaskProgress);
            Assert.IsTrue(taskInfo.IsTaskState(TaskState.Doing));
        }

        [Test]
        public void TaskInfo_FromMessageAndToMessage_RoundTrip()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(OverwriteTaskId);

            TaskInfoProto proto = TaskInfoProto.Create();
            proto.ConfigId = OverwriteTaskId;
            proto.TaskProgress = 1;
            proto.TaskState = (int) TaskState.Complete;
            taskInfo.FromMessage(proto);

            Assert.AreEqual(1, taskInfo.TaskProgress);
            Assert.AreEqual((int) TaskState.Complete, taskInfo.TaskState);

            TaskInfoProto back = taskInfo.ToMessage();
            Assert.AreEqual(proto.ConfigId, back.ConfigId);
            Assert.AreEqual(proto.TaskProgress, back.TaskProgress);
            Assert.AreEqual(proto.TaskState, back.TaskState);
        }

        [Test]
        public void UpdateProgress_OverwriteTask_ReplacesValue()
        {
            // Type=1（升级）是覆盖语义：服务端下发的是"当前等级"，不能累加
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(OverwriteTaskId);

            taskInfo.UpdateProgress(5);
            Assert.AreEqual(5, taskInfo.TaskProgress, "覆盖语义下进度应等于下发值");

            taskInfo.UpdateProgress(1);
            Assert.AreEqual(1, taskInfo.TaskProgress, "再来一次也是覆盖，不是 6");
        }

        [Test]
        public void UpdateProgress_AddTask_Accumulates()
        {
            // Type=2（打造）是累加语义
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(AddTaskId);

            taskInfo.UpdateProgress(2);
            taskInfo.UpdateProgress(3);

            Assert.AreEqual(5, taskInfo.TaskProgress);
        }

        [Test]
        public void IsCompleteProgress_BoundaryIsTargetCount()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(OverwriteTaskId);
            int target = TaskConfigCategory.Instance.Get(OverwriteTaskId).TaskTargetCount;
            Assert.AreEqual(2, target);

            taskInfo.UpdateProgress(target - 1);
            Assert.IsFalse(taskInfo.IsCompleteProgress(), "差 1 点不算完成");

            taskInfo.UpdateProgress(target);
            Assert.IsTrue(taskInfo.IsCompleteProgress(), "刚好达标就算完成");
        }

        [Test]
        public void TryCompleteTask_OnlyWhenDoingAndProgressReached()
        {
            TaskInfo taskInfo = this.Root.AddChild<TaskInfo, int>(OverwriteTaskId);

            taskInfo.TryCompleteTask();
            Assert.IsTrue(taskInfo.IsTaskState(TaskState.Doing), "进度没到不该变成 Complete");

            taskInfo.UpdateProgress(99);
            taskInfo.TryCompleteTask();
            Assert.IsTrue(taskInfo.IsTaskState(TaskState.Complete));

            // 已领取的任务不会被"再完成"一次（避免重复弹红点/重复发奖）
            taskInfo.SetTaskState(TaskState.Recieved);
            taskInfo.TryCompleteTask();
            Assert.IsTrue(taskInfo.IsTaskState(TaskState.Recieved));
        }

        [Test]
        public void AddOrUpdateTaskInfo_InsertsThenUpdatesInPlace()
        {
            TaskComponent taskComponent = this.Root.GetComponent<TaskComponent>();

            taskComponent.AddOrUpdateTaskInfo(NewProto(OverwriteTaskId, 0, TaskState.Doing));
            Assert.AreEqual(1, taskComponent.TaskInfoDic.Count);
            Assert.AreEqual(1, taskComponent.ChildrenCount());

            long entityId = taskComponent.GetTaskInfoById(OverwriteTaskId).Id;

            taskComponent.AddOrUpdateTaskInfo(NewProto(OverwriteTaskId, 1, TaskState.Doing));

            Assert.AreEqual(1, taskComponent.TaskInfoDic.Count, "同一个 ConfigId 再来一次是更新，不是新增");
            Assert.AreEqual(1, taskComponent.ChildrenCount());
            Assert.AreEqual(entityId, taskComponent.GetTaskInfoById(OverwriteTaskId).Id, "更新必须复用同一个 TaskInfo 实例");
            Assert.AreEqual(1, taskComponent.GetTaskInfoById(OverwriteTaskId).TaskProgress);
        }

        [Test]
        public void GetTaskInfoById_Missing_ReturnsNull()
        {
            TaskComponent taskComponent = this.Root.GetComponent<TaskComponent>();

            Assert.IsNull(taskComponent.GetTaskInfoById(1234), "查不存在的任务要返回 null，不能抛");
        }

        [Test]
        public void GetTaskInfoCount_ExcludesRecievedAndSortsByStateDesc()
        {
            TaskComponent taskComponent = this.Root.GetComponent<TaskComponent>();
            taskComponent.AddOrUpdateTaskInfo(NewProto(1, 0, TaskState.Doing));
            taskComponent.AddOrUpdateTaskInfo(NewProto(2, 0, TaskState.Complete));
            taskComponent.AddOrUpdateTaskInfo(NewProto(3, 0, TaskState.Recieved));

            Assert.AreEqual(2, taskComponent.GetTaskInfoCount(), "已领取的不进列表");

            Assert.AreEqual(2, taskComponent.GetTaskInfoByIndex(0).ConfigId, "Complete 排在 Doing 前面");
            Assert.AreEqual(1, taskComponent.GetTaskInfoByIndex(1).ConfigId);
            Assert.IsNull(taskComponent.GetTaskInfoByIndex(2), "越界返回 null");
        }

        [Test]
        public void IsExistTaskComplete_TracksCompletableTasks()
        {
            TaskComponent taskComponent = this.Root.GetComponent<TaskComponent>();
            taskComponent.AddOrUpdateTaskInfo(NewProto(1, 0, TaskState.Doing));
            Assert.IsFalse(taskComponent.IsExistTaskComplete());

            taskComponent.AddOrUpdateTaskInfo(NewProto(2, 0, TaskState.Complete));
            Assert.IsTrue(taskComponent.IsExistTaskComplete());
        }

        [Test]
        public void AddOrUpdateTaskInfo_CompletableTask_RaisesTaskRedDot()
        {
            // 跨层联调：TaskComponent → UpdateTaskInfo 事件 → RedDotHelper → RedDotComponent。
            // 没挂 RedDotComponent 时 RedDotHelper 会打 "redDotComponent is not exist!"，所以这里跟生产一样先挂上。
            RedDotComponent redDotComponent = ClientTestHost.AddRedDot(this.Root);
            TaskComponent taskComponent = this.Root.GetComponent<TaskComponent>();

            taskComponent.AddOrUpdateTaskInfo(NewProto(1, 1, TaskState.Doing));
            Assert.AreEqual(0, redDotComponent.RedDotNodeRetainCount["Task"], "任务还没完成，Task 红点不该亮");

            taskComponent.AddOrUpdateTaskInfo(NewProto(1, 2, TaskState.Complete));

            Assert.GreaterOrEqual(redDotComponent.RedDotNodeRetainCount["Task"], 1, "任务可领取时 Task 红点必须亮");
            AssertNoErrorLog("任务完成 → 红点联动");
        }

        private static TaskInfoProto NewProto(int configId, int progress, TaskState state)
        {
            TaskInfoProto proto = TaskInfoProto.Create();
            proto.ConfigId = configId;
            proto.TaskProgress = progress;
            proto.TaskState = (int) state;
            return proto;
        }
    }
}
