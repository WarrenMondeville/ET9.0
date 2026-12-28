using System.Collections.Generic;

namespace Lemon
{
    /// <summary>
    /// 帧同步房间。客户端挂在客户端根场景上，服务端挂在 RoomRoot 纤程的根场景上。
    /// LSWorld 做成 Room 的子实体，可以同时存在多个 LSWorld（比如守望先锋有两层世界）。
    /// </summary>
    public class Room: Entity, IScene
    {
        public Fiber Fiber { get; set; }

        public int SceneType { get; set; }

        public string Name { get; set; }

        public long StartTime { get; set; }

        // 帧缓存
        public FrameBuffer FrameBuffer { get; set; }

        // 计算 fixedTime，fixedTime 在客户端是动态调整的，会做时间膨胀缩放
        public FixedTimeCounter FixedTimeCounter { get; set; }

        // 玩家 id 列表
        public List<long> PlayerIds { get; } = new(LSConstValue.MatchCount);

        // 预测帧
        public int PredictionFrame { get; set; } = -1;

        // 权威帧
        public int AuthorityFrame { get; set; } = -1;

        // 存档
        public Replay Replay { get; set; } = new();

        private EntityRef<LSWorld> lsWorld;

        public LSWorld LSWorld
        {
            get
            {
                return this.lsWorld;
            }
            set
            {
                this.AddChild(value);
                this.lsWorld = value;
            }
        }

        public bool IsReplay { get; set; }

        public int SpeedMultiply { get; set; }
    }
}
