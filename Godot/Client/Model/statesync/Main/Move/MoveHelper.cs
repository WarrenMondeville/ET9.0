using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Client
{
    public static partial class MoveHelper
    {
        // 可以多次调用，多次调用的话会取消上一次的协程
        public static async UniTask<int> MoveToAsync(this Unit unit, float3 targetPos, CancellationToken cancellationToken = default)
        {
            C2M_PathfindingResult msg = C2M_PathfindingResult.Create();
            msg.Position = targetPos;
            unit.Root().GetNode<ClientSenderNode>().Send(msg);

            ObjectWait objectWait = unit.GetNode<ObjectWait>();
            
            // 要取消上一次的移动协程
            objectWait.Notify(new Wait_UnitStop() { Error = WaitTypeError.Cancel });
            
            // 一直等到unit发送stop
            Wait_UnitStop waitUnitStop = await objectWait.Wait<Wait_UnitStop>(cancellationToken);
            if (cancellationToken.IsCancellationRequested)
            {
                return WaitTypeError.Cancel;
            }
            return waitUnitStop.Error;
        }
        
        public static async UniTask MoveToAsync(this Unit unit, List<float3> path)
        {
            float speed = unit.GetNode<NumericNode>().GetAsFloat(NumericType.Speed);
            MoveNode moveNode = unit.GetNode<MoveNode>();
            await moveNode.MoveToAsync(path, speed);
        }
    }
}