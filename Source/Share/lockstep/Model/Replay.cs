using System.Collections.Generic;
using MemoryPack;

namespace Lemon
{
    /// <summary>
    /// 战斗录像：单位初始信息 + 每帧输入 + 定期快照，可用于回放/跳转。
    /// </summary>
    [MemoryPackable]
    public partial class Replay
    {
        [MemoryPackOrder(1)]
        public List<LockStepUnitInfo> UnitInfos;

        [MemoryPackOrder(2)]
        public List<OneFrameInputs> FrameInputs = new();

        [MemoryPackOrder(3)]
        public List<byte[]> Snapshots = new();
    }
}
