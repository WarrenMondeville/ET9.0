using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using MongoDB.Bson;

namespace Lemon.Server
{
    public static partial class TransferHelper
    {
        public static async UniTask TransferAtFrameFinish(Unit unit, ActorId sceneInstanceId, string sceneName)
        {
            await unit.Fiber().WaitFrameFinish();

            await TransferHelper.Transfer(unit, sceneInstanceId, sceneName);
        }
        

        public static async UniTask Transfer(Unit unit, ActorId sceneInstanceId, string sceneName)
        {
            Scene root = unit.Root();
            
            // location加锁
            long unitId = unit.Id;
            
            M2M_UnitTransferRequest request = M2M_UnitTransferRequest.Create();
            request.OldActorId = unit.GetActorId();
            request.Unit = unit.ToBson();
            foreach (Entity entity in unit.Nodes.Values)
            {
                if (entity is ITransfer)
                {
                    request.Entitys.Add(entity.ToBson());
                }
            }
            unit.Dispose();
            
            await root.GetNode<LocationProxyNode>().Lock(LocationType.Unit, unitId, request.OldActorId);
            await root.GetNode<MessageSender>().Call(sceneInstanceId, request);
        }
    }
}