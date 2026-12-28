using System.Threading.Tasks;
using Lemon.Client;
using Xunit;

namespace Lemon.ClientTests
{
    /// <summary>
    /// 请求入口的"前置校验"分支：这些方法在真正发协议前会先做本地判定并 return 错误码。
    ///
    /// 价值在于<b>不用联网也不用起服务端</b>就能覆盖业务口径（物品不存在、任务未完成、
    /// 材料不足、背包已满），这几条恰好是玩家最常撞到、也最容易改错的路径。
    /// 校验通过之后的部分要走 <c>ClientSenderNode.Call</c>，属于联调范畴，不在单元测试里伪造。
    /// </summary>
    public class ClientRequestGuardTests: ClientTestBase
    {
        [Fact]
        public void SellBagItem_MissingItem_ReturnsItemNotExist()
        {
            int errorCode = ClientTestHost.RunSync(ItemApplyHelper.SellBagItem(this.Root, 999));

            Assert.Equal(ErrorCode.ERR_ItemNotExist, errorCode);
            AssertNoErrorLog("背包里没有这件物品时卖东西");
        }

        [Fact]
        public async Task EquipItem_MissingItem_ReturnsItemNotExist()
        {
            int errorCode = await ItemApplyHelper.EquipItem(this.Root, 999);

            Assert.Equal(ErrorCode.ERR_ItemNotExist, errorCode);
        }

        [Fact]
        public async Task UnEquipItem_MissingItem_ReturnsItemNotExist()
        {
            int errorCode = await ItemApplyHelper.UnEquipItem(this.Root, 999);

            Assert.Equal(ErrorCode.ERR_ItemNotExist, errorCode);
        }

        [Fact]
        public async Task EquipItem_ExistingBagItem_PassesLocalCheck()
        {
            // 本地校验通过 → 走到 ClientSenderNode.Call。测试场景里没有这个组件（登录流程才挂），
            // 调用抛出的异常被 ItemApplyHelper 统一收敛成 ERR_NetWorkError。
            // 这条的意义是"前置校验放行了"：如果哪天校验写错，这里会变成 ERR_ItemNotExist。
            ItemHelper.AddItem(this.Root, new ItemInfo { ItemUid = 1, ItemConfigId = 1001 }, ItemContainerType.Bag);

            int errorCode = await ItemApplyHelper.EquipItem(this.Root, 1);

            Assert.Equal(ErrorCode.ERR_NetWorkError, errorCode);
        }

        [Fact]
        public void GetTaskReward_MissingTask_ReturnsNoTaskInfo()
        {
            int errorCode = ClientTestHost.RunSync(TaskHelper.GetTaskReward(this.Root, 1234));

            Assert.Equal(ErrorCode.ERR_NoTaskInfoExsit, errorCode);
        }

        [Fact]
        public void GetTaskReward_IncompleteTask_ReturnsNotCompleted()
        {
            TaskNode taskNode = this.Root.GetNode<TaskNode>();
            TaskInfoProto proto = TaskInfoProto.Create();
            proto.ConfigId = 1;
            proto.TaskProgress = 0;
            proto.TaskState = (int) TaskState.Doing;
            taskNode.AddOrUpdateTaskInfo(proto);

            int errorCode = ClientTestHost.RunSync(TaskHelper.GetTaskReward(this.Root, 1));

            Assert.Equal(ErrorCode.ERR_NoTaskCompleted, errorCode);
        }

        [Fact]
        public void StartProduction_UnknownConfig_ReturnsMakeConfigNotExist()
        {
            int errorCode = ClientTestHost.RunSync(ForgeHelper.StartProduction(this.Root, 9999));

            Assert.Equal(ErrorCode.ERR_MakeConfigNotExist, errorCode);
        }

        [Fact]
        public void StartProduction_NotEnoughMaterial_ReturnsConsumNotEnough()
        {
            // 配方 1 要 ConsumId=3017 共 60 个；新建单位的数值表是空的 → 材料为 0
            ClientTestHost.CreateMyUnit(this.Root);

            int errorCode = ClientTestHost.RunSync(ForgeHelper.StartProduction(this.Root, 1));

            Assert.Equal(ErrorCode.ERR_ConsumNotEnough, errorCode);
        }

        [Fact]
        public void StartProduction_EnoughMaterial_PassesLocalCheck()
        {
            // 材料够 → 放行到 Call（测试场景没有 ClientSenderNode）→ 异常收敛成网络错误。
            // 顺带证明 ConsumId 是按 NumericType 从"我的单位"数值里读的。
            Unit unit = ClientTestHost.CreateMyUnit(this.Root);
            ForgeProductionConfig config = ForgeProductionConfigCategory.Instance.Get(1);
            unit.GetNode<NumericNode>().SetNoEvent(config.ConsumId, config.ConsumeCount);

            int errorCode = ClientTestHost.RunSync(ForgeHelper.StartProduction(this.Root, 1));

            Assert.Equal(ErrorCode.ERR_NetWorkError, errorCode);
        }

        [Fact]
        public async Task ReceivedProductionItem_FullBag_ReturnsBagMaxLoad()
        {
            // 上限 0 → ItemsDic.Count(0) >= 0 恒真，稳定命中"背包已满"
            Unit unit = ClientTestHost.CreateMyUnit(this.Root);
            unit.GetNode<NumericNode>().SetNoEvent(NumericType.MaxBagCapcity, 0);

            int errorCode = await ForgeHelper.RecievedProductionItem(this.Root, 1);

            Assert.Equal(ErrorCode.ERR_BagmaxLoadError, errorCode);
        }
    }
}
