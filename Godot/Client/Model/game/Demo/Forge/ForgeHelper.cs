using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using Lemon.EventType;

namespace Lemon.Client
{
    public static class ForgeHelper
    {
        //请求开始生产物品
        public static async UniTask<int> StartProduction(Scene scene, int productionId)
        {
            //判定生成配方是否存在
            if (!ForgeProductionConfigCategory.Instance.Contain(productionId))
            {
                return ErrorCode.ERR_MakeConfigNotExist;
            }
            
            //判定生产材料数量是否满足
            var config = ForgeProductionConfigCategory.Instance.Get(productionId);
            int materialCount = UnitHelper.GetMyUnitNumericNode(CurrentScenesNode.CurrentScene(scene)).GetAsInt(config.ConsumId);
            if (materialCount<config.ConsumeCount)
            {
                return ErrorCode.ERR_ConsumNotEnough;
            }

            M2C_StartProduction msg = null;
            try
            {
                msg = await scene.GetNode<ClientSenderNode>().Call(C2M_StartProduction.Create().With(__m => { __m.ConfigId = productionId; })) as M2C_StartProduction;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (msg.Error != ErrorCode.ERR_Success)
            {
                return msg.Error;
            }

            scene.GetNode<ForgeNode>().AddOrUpdateProductionQueue(msg.ProductionProto);
            return ErrorCode.ERR_Success;
        }

        //请求获取生产好的物品
        public static async Task<int> RecievedProductionItem(Scene zoneScene, long productionId)
        {
            if (zoneScene.GetNode<BagNode>().IsMaxLoad())
            {
                return ErrorCode.ERR_BagmaxLoadError;
            }

            M2C_ReceiveProduction msg = null;
            try
            {
                msg = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_ReceiveProduction.Create().With(__m => { __m.ProductionId = productionId; })) as M2C_ReceiveProduction;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (msg.Error!=ErrorCode.ERR_Success)
            {
                return msg.Error;
            }
            zoneScene.GetNode<ForgeNode>().AddOrUpdateProductionQueue(msg.ProductionProto);
            
            return msg.Error;
        }
    }
}